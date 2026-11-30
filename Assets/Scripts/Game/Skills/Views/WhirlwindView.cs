using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class WhirlwindView : Skill
{
    private const float FullTurn = 360f;
    private const float MinAimSqrDistance = 0.0001f;
    private const float AngleEpsilon = 0.01f;

    private struct SweepHit
    {
        public Block Block;
        public float Angle;
    }

    [Header("Slash")]
    [SerializeField] private Sprite _slashSprite;
    [SerializeField] private float _spinDuration = 0.3f;
    [SerializeField] private float _fadeDuration = 0.1f;
    [SerializeField] private float _spriteAngleOffset;
    [SerializeField] private int _sortingOrder = 10;

    private readonly List<SweepHit> _hits = new List<SweepHit>();

    private readonly SkillEffectPool _effectPool = new SkillEffectPool("WhirlwindSlash");

    private CancellationTokenSource _spinCts;

    protected override string SkillId
    {
        get { return SkillIds.Whirlwind; }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CancelSpins();
    }

    protected override void OnDestroy()
    {
        _effectPool.Dispose();
        base.OnDestroy();
    }

    protected override void Execute(Block target)
    {
        PlaySfx(SfxIds.Whirlwind);

        float range = Range;
        Vector2 origin = transform.position;
        float startAngle = GetStartAngle(origin, target);

        CollectHits(origin, range, startAngle);

        SweepHit[] hits = _hits.ToArray();
        _hits.Clear();

        if (_spinCts == null)
        {
            _spinCts = new CancellationTokenSource();
        }

        SpinAsync(startAngle, range, hits, Damage, _spinCts.Token).Forget();
    }

    private async UniTaskVoid SpinAsync(float startAngle, float range, SweepHit[] hits, double damage, CancellationToken token)
    {
        float scale = _slashSprite != null ? GetFitScale(range) : 0f;
        SpriteRenderer slash = _effectPool.Get(_slashSprite, transform.position, startAngle + _spriteAngleOffset, scale, _sortingOrder);
        float swept = 0f;
        int nextIndex = 0;

        try
        {
            while (true)
            {
                swept = GetNextSwept(swept);

                while (nextIndex < hits.Length && hits[nextIndex].Angle <= swept)
                {
                    DamageBlock(hits[nextIndex].Block, damage);
                    nextIndex++;
                }

                UpdateSlash(slash, startAngle + swept);

                if (swept >= FullTurn) { break; }

                bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

                if (isCanceled) { return; }
            }

            await FadeOutAsync(slash, startAngle, token);
        }
        finally
        {
            _effectPool.Release(slash);
        }
    }

    private float GetNextSwept(float swept)
    {
        if (_spinDuration <= 0f) { return FullTurn; }

        return Mathf.Min(FullTurn, swept + FullTurn * Time.deltaTime / _spinDuration);
    }

    private async UniTask FadeOutAsync(SpriteRenderer slash, float startAngle, CancellationToken token)
    {
        if (slash == null || _fadeDuration <= 0f) { return; }

        Color color = slash.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled || slash == null) { return; }

            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsed / _fadeDuration);
            slash.color = color;
            UpdateSlash(slash, startAngle + FullTurn);
        }
    }

    private void UpdateSlash(SpriteRenderer slash, float angle)
    {
        if (slash == null) { return; }

        slash.transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0f, 0f, angle + _spriteAngleOffset));
    }

    private float GetFitScale(float range)
    {
        Vector3 extents = _slashSprite.bounds.extents;
        float radius = Mathf.Max(extents.x, extents.y);

        return radius > 0f ? range / radius : 1f;
    }

    private void CancelSpins()
    {
        if (_spinCts == null) { return; }

        _spinCts.Cancel();
        _spinCts.Dispose();
        _spinCts = null;
    }

    private void CollectHits(Vector2 origin, float range, float startAngle)
    {
        _hits.Clear();

        foreach (Block block in FindAliveInRadius(origin, range))
        {
            Vector2 offset = (Vector2)block.transform.position - origin;
            float blockAngle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
            float sweepAngle = Mathf.Repeat(blockAngle - startAngle, FullTurn);

            if (sweepAngle > FullTurn - AngleEpsilon)
            {
                sweepAngle = 0f;
            }

            _hits.Add(new SweepHit { Block = block, Angle = sweepAngle });
        }

        _hits.Sort(CompareByAngle);
    }

    private static int CompareByAngle(SweepHit a, SweepHit b)
    {
        return a.Angle.CompareTo(b.Angle);
    }

    private static float GetStartAngle(Vector2 origin, Block target)
    {
        if (target != null)
        {
            Vector2 toTarget = (Vector2)target.transform.position - origin;

            if (toTarget.sqrMagnitude > MinAimSqrDistance)
            {
                return Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            }
        }

        return Random.Range(0f, FullTurn);
    }
}
