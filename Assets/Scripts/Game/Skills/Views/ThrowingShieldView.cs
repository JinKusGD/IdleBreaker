using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

public class ThrowingShieldView : Skill
{
    private const string EffectName = "ThrowingShieldEffect";

    private struct ThrowSettings
    {
        public double Damage;
        public int HitCount;
        public double Chance;
        public float Radius;
        public double DamageRatio;
    }

    [Header("Shield")]
    [SerializeField] private Sprite _shieldSprite;
    [SerializeField] private float _shieldScale = 1f;
    [SerializeField] private float _hopDuration = 0.1f;
    [SerializeField] private float _returnDuration = 0.15f;
    [SerializeField] private float _spinSpeed = 1080f;
    [SerializeField] private int _sortingOrder = 20;

    private readonly SkillEffectPool _effectPool = new SkillEffectPool(EffectName);

    private CancellationTokenSource _throwCts;

    protected override string SkillId
    {
        get { return SkillIds.ThrowingShield; }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CancelThrows();
    }

    protected override void OnDestroy()
    {
        _effectPool.Dispose();
        base.OnDestroy();
    }

    protected override void Execute(Block target)
    {
        PlaySfx(SfxIds.ThrowingShield);

        if (_throwCts == null)
        {
            _throwCts = new CancellationTokenSource();
        }

        ThrowSettings settings = new ThrowSettings
        {
            Damage = Damage,
            HitCount = ViewModel.HitCount,
            Chance = ViewModel.Chance,
            Radius = ViewModel.Radius,
            DamageRatio = ViewModel.SubDamageRatio
        };

        ThrowAsync(target, settings, _throwCts.Token).Forget();
    }

    private async UniTaskVoid ThrowAsync(Block target, ThrowSettings settings, CancellationToken token)
    {
        Vector2 position = transform.position;
        SpriteRenderer shield = _effectPool.Get(_shieldSprite, position, 0f, _shieldScale, _sortingOrder);
        List<Block> visitedBlocks = ListPool<Block>.Get();
        Block current = target;
        double damage = settings.Damage;
        int hitCount = 0;

        try
        {
            while (current != null && hitCount < settings.HitCount)
            {
                Vector2 destination = current.transform.position;
                bool isArrived = await MoveAsync(shield, position, destination, token);

                if (!isArrived) { return; }

                position = destination;
                visitedBlocks.Add(current);

                if (current != null && current.IsAlive)
                {
                    DamageBlock(current, damage);
                    hitCount++;

                    if (!RollChance(settings.Chance)) { break; }

                    damage *= settings.DamageRatio;
                }

                current = FindNextTarget(position, settings.Radius, visitedBlocks);
            }

            await ReturnAsync(shield, position, token);
        }
        finally
        {
            ListPool<Block>.Release(visitedBlocks);
            _effectPool.Release(shield);
        }
    }

    private async UniTask<bool> MoveAsync(SpriteRenderer shield, Vector2 from, Vector2 to, CancellationToken token)
    {
        float progress = 0f;

        while (true)
        {
            progress = GetNextProgress(progress, _hopDuration);
            UpdateShield(shield, Vector2.Lerp(from, to, progress));

            if (progress >= 1f) { return true; }

            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return false; }
        }
    }

    private async UniTask ReturnAsync(SpriteRenderer shield, Vector2 from, CancellationToken token)
    {
        if (shield == null) { return; }

        float progress = 0f;

        while (true)
        {
            progress = GetNextProgress(progress, _returnDuration);
            UpdateShield(shield, Vector2.Lerp(from, transform.position, progress));

            if (progress >= 1f) { return; }

            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return; }
        }
    }

    private void UpdateShield(SpriteRenderer shield, Vector2 position)
    {
        if (shield == null) { return; }

        Transform shieldTransform = shield.transform;
        shieldTransform.position = position;
        shieldTransform.Rotate(0f, 0f, -_spinSpeed * Time.deltaTime);
    }

    private static bool RollChance(double chance)
    {
        if (chance >= 1d) { return true; }

        if (chance <= 0d) { return false; }

        return Random.value < chance;
    }

    private static float GetNextProgress(float progress, float duration)
    {
        if (duration <= 0f) { return 1f; }

        return Mathf.Min(1f, progress + Time.deltaTime / duration);
    }

    private void CancelThrows()
    {
        if (_throwCts == null) { return; }

        _throwCts.Cancel();
        _throwCts.Dispose();
        _throwCts = null;
    }

    private static Block FindNextTarget(Vector2 position, float radius, List<Block> visitedBlocks)
    {
        Block nearest = null;
        float nearestSqrDistance = float.PositiveInfinity;

        foreach (Block block in FindAliveInRadius(position, radius))
        {
            if (visitedBlocks.Contains(block)) { continue; }

            float sqrDistance = ((Vector2)block.transform.position - position).sqrMagnitude;

            if (sqrDistance < nearestSqrDistance)
            {
                nearest = block;
                nearestSqrDistance = sqrDistance;
            }
        }

        return nearest;
    }
}
