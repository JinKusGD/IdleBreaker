using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ShieldBashView : Skill
{
    private const string ShieldName = "ShieldBashShield";
    private const string ShockwaveName = "ShieldBashShockwave";

    private struct SplashHit
    {
        public Block Block;
        public float Distance;
    }

    [Header("Shield")]
    [SerializeField] private Sprite _shieldSprite;
    [SerializeField] private float _shieldScale = 1f;
    [SerializeField] private float _thrustDuration = 0.1f;
    [SerializeField] private float _shieldFadeDuration = 0.15f;
    [SerializeField] private int _shieldSortingOrder = 20;

    [Header("Shockwave")]
    [SerializeField] private Sprite _shockwaveSprite;
    [SerializeField] private float _expandDuration = 0.25f;
    [SerializeField] private int _sortingOrder = 10;

    private readonly List<SplashHit> _splashHits = new List<SplashHit>();
    private readonly SkillEffectPool _shieldPool = new SkillEffectPool(ShieldName);
    private readonly SkillEffectPool _shockwavePool = new SkillEffectPool(ShockwaveName);

    private CancellationTokenSource _bashCts;

    protected override string SkillId
    {
        get { return SkillIds.ShieldBash; }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CancelBashes();
    }

    protected override void OnDestroy()
    {
        _shieldPool.Dispose();
        _shockwavePool.Dispose();

        base.OnDestroy();
    }

    protected override void Execute(Block target)
    {
        PlaySfx(SfxIds.ShieldBash);

        Vector2 origin = transform.position;
        Vector2 center = target.transform.position;
        float radius = ViewModel.Radius;
        double damage = Damage;
        double splashDamage = damage * ViewModel.SubDamageRatio;

        CollectSplashHits(center, radius, target);

        SplashHit[] hits = _splashHits.ToArray();
        _splashHits.Clear();

        if (_bashCts == null)
        {
            _bashCts = new CancellationTokenSource();
        }

        BashAsync(origin, center, target, radius, hits, damage, splashDamage, _bashCts.Token).Forget();
    }

    private async UniTaskVoid BashAsync(Vector2 origin, Vector2 center, Block target, float radius, SplashHit[] hits, double damage, double splashDamage, CancellationToken token)
    {
        SpriteRenderer shield = _shieldPool.Get(_shieldSprite, origin, 0f, _shieldScale, _shieldSortingOrder);

        try
        {
            bool isArrived = await ThrustAsync(shield, origin, center, token);

            if (!isArrived) { return; }

            DamageBlock(target, damage);
            PlaySfx(SfxIds.Shockwave);
            ShockwaveAsync(center, radius, hits, splashDamage, token).Forget();

            await FadeOutAsync(shield, _shieldFadeDuration, token);
        }
        finally
        {
            _shieldPool.Release(shield);
        }
    }

    private async UniTask<bool> ThrustAsync(SpriteRenderer shield, Vector2 origin, Vector2 center, CancellationToken token)
    {
        float progress = 0f;

        while (true)
        {
            progress = GetNextProgress(progress, _thrustDuration);

            if (shield != null)
            {
                shield.transform.position = Vector2.Lerp(origin, center, progress);
            }

            if (progress >= 1f) { return true; }

            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return false; }
        }
    }

    private async UniTaskVoid ShockwaveAsync(Vector2 center, float radius, SplashHit[] hits, double splashDamage, CancellationToken token)
    {
        SpriteRenderer shockwave = _shockwavePool.Get(_shockwaveSprite, center, 0f, 0f, _sortingOrder);
        float maxScale = shockwave != null ? GetFitScale(radius) : 0f;
        float progress = 0f;
        int nextIndex = 0;

        try
        {
            while (true)
            {
                progress = GetNextProgress(progress, _expandDuration);
                float currentRadius = radius * progress;

                while (nextIndex < hits.Length && (progress >= 1f || hits[nextIndex].Distance <= currentRadius))
                {
                    DamageBlock(hits[nextIndex].Block, splashDamage);
                    nextIndex++;
                }

                UpdateShockwave(shockwave, maxScale, progress);

                if (progress >= 1f) { break; }

                bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

                if (isCanceled) { return; }
            }
        }
        finally
        {
            _shockwavePool.Release(shockwave);
        }
    }

    private static async UniTask FadeOutAsync(SpriteRenderer effect, float duration, CancellationToken token)
    {
        if (effect == null || duration <= 0f) { return; }

        Color color = effect.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled || effect == null) { return; }

            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
            effect.color = color;
        }
    }

    private static float GetNextProgress(float progress, float duration)
    {
        if (duration <= 0f) { return 1f; }

        return Mathf.Min(1f, progress + Time.deltaTime / duration);
    }

    private static void UpdateShockwave(SpriteRenderer shockwave, float maxScale, float progress)
    {
        if (shockwave == null) { return; }

        shockwave.transform.localScale = Vector3.one * (maxScale * progress);

        Color color = shockwave.color;
        color.a = 1f - progress * progress;
        shockwave.color = color;
    }

    private float GetFitScale(float radius)
    {
        Vector3 extents = _shockwaveSprite.bounds.extents;
        float spriteRadius = Mathf.Max(extents.x, extents.y);

        return spriteRadius > 0f ? radius / spriteRadius : 1f;
    }

    private void CancelBashes()
    {
        if (_bashCts == null) { return; }

        _bashCts.Cancel();
        _bashCts.Dispose();
        _bashCts = null;
    }

    private void CollectSplashHits(Vector2 center, float radius, Block target)
    {
        _splashHits.Clear();

        foreach (Block block in FindAliveInRadius(center, radius))
        {
            if (block == target) { continue; }

            float distance = Vector2.Distance(block.transform.position, center);
            _splashHits.Add(new SplashHit { Block = block, Distance = distance });
        }

        _splashHits.Sort(CompareByDistance);
    }

    private static int CompareByDistance(SplashHit splashHit1, SplashHit splashHit2)
    {
        return splashHit1.Distance.CompareTo(splashHit2.Distance);
    }
}
