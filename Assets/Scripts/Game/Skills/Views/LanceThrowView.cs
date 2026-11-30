using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class LanceThrowView : Skill
{
    private const float AimSafetyRatio = 0.95f;
    private const float MinAimDistance = 0.0001f;

    private struct LanceHit
    {
        public Block Block;
        public float Distance;
    }

    [Header("Projectile")]
    [SerializeField] private Sprite _projectileSprite;
    [SerializeField] private float _flightDuration = 0.5f;
    [SerializeField] private float _projectileScale = 1f;
    [SerializeField] private float _spriteAngleOffset;
    [SerializeField] private int _sortingOrder = 10;
    [SerializeField] private float _fadeDuration = 0.1f;

    [Header("Aim")]
    [SerializeField] private float _aimSpreadAngle = 20f;

    private readonly List<LanceHit> _hits = new List<LanceHit>();

    private readonly SkillEffectPool _effectPool = new SkillEffectPool("LanceProjectile");

    private CancellationTokenSource _throwCts;

    protected override string SkillId
    {
        get { return SkillIds.LanceThrow; }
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
        float range = Range;
        float halfWidth = ViewModel.Radius;
        int pierceCount = ViewModel.HitCount;

        Vector2 origin = transform.position;
        Vector2 direction = GetAimDirection(origin, target, halfWidth);

        CollectHits(origin, direction, range, halfWidth, pierceCount);

        LanceHit[] hits = _hits.ToArray();
        _hits.Clear();

        float speed = _flightDuration > 0f ? range / _flightDuration : 0f;

        if (_throwCts == null)
        {
            _throwCts = new CancellationTokenSource();
        }

        ThrowAsync(origin, direction, range, speed, hits, Damage, _throwCts.Token).Forget();
    }

    private async UniTaskVoid ThrowAsync(Vector2 origin, Vector2 direction, float travelDistance, float speed, LanceHit[] hits, double damage, CancellationToken token)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + _spriteAngleOffset;

        SpriteRenderer projectile = _effectPool.Get(_projectileSprite, origin, angle, _projectileScale, _sortingOrder);
        float travelled = 0f;
        int nextIndex = 0;

        try
        {
            while (true)
            {
                travelled = speed > 0f ? Mathf.Min(travelDistance, travelled + speed * Time.deltaTime) : travelDistance;

                while (nextIndex < hits.Length && hits[nextIndex].Distance <= travelled)
                {
                    DamageBlock(hits[nextIndex].Block, damage);
                    nextIndex++;
                }

                if (projectile != null)
                {
                    projectile.transform.position = origin + direction * travelled;
                }

                if (travelled >= travelDistance) { break; }

                bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

                if (isCanceled) { return; }
            }

            await FadeOutAsync(projectile, token);
        }
        finally
        {
            _effectPool.Release(projectile);
        }
    }

    private async UniTask FadeOutAsync(SpriteRenderer projectile, CancellationToken token)
    {
        if (projectile == null || _fadeDuration <= 0f) { return; }

        Color color = projectile.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled || projectile == null) { return; }

            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsed / _fadeDuration);
            projectile.color = color;
        }
    }

    private void CancelThrows()
    {
        if (_throwCts == null) { return; }

        _throwCts.Cancel();
        _throwCts.Dispose();
        _throwCts = null;
    }

    private void CollectHits(Vector2 origin, Vector2 direction, float range, float halfWidth, int pierceCount)
    {
        _hits.Clear();

        foreach (Block block in FindAliveInRadius(origin, range))
        {
            Vector2 offset = (Vector2)block.transform.position - origin;
            float distance = Vector2.Dot(offset, direction);

            if (distance < -halfWidth || distance > range) { continue; }

            float sideDistance = Mathf.Abs(offset.x * direction.y - offset.y * direction.x);

            if (sideDistance > halfWidth) { continue; }

            InsertByDistance(new LanceHit { Block = block, Distance = distance }, pierceCount);
        }
    }

    private void InsertByDistance(LanceHit hit, int pierceCount)
    {
        int index = _hits.Count;

        while (index > 0 && _hits[index - 1].Distance > hit.Distance)
        {
            index--;
        }

        if (index >= pierceCount) { return; }

        _hits.Insert(index, hit);

        if (_hits.Count > pierceCount)
        {
            _hits.RemoveAt(pierceCount);
        }
    }

    private Vector2 GetAimDirection(Vector2 origin, Block target, float halfWidth)
    {
        float baseAngle = Random.Range(0f, 360f);
        float spread = Mathf.Clamp(_aimSpreadAngle, 0f, 180f);

        if (target != null)
        {
            Vector2 toTarget = (Vector2)target.transform.position - origin;
            float distance = toTarget.magnitude;

            if (distance > MinAimDistance)
            {
                baseAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
                spread = Mathf.Min(spread, GetMaxSpreadToHit(distance, halfWidth));
            }
        }

        float angle = (baseAngle + Random.Range(-spread, spread)) * Mathf.Deg2Rad;

        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    private static float GetMaxSpreadToHit(float distance, float halfWidth)
    {
        if (distance <= halfWidth) { return 180f; }

        return Mathf.Asin(halfWidth / distance) * Mathf.Rad2Deg * AimSafetyRatio;
    }
}
