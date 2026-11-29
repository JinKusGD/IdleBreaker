using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

public class ArrowRainView : Skill
{
    private const string EffectName = "ArrowRainArrow";

    [Header("Arrow")]
    [SerializeField] private Sprite _arrowSprite;
    [SerializeField] private float _arrowScale = 1f;
    [SerializeField] private float _spriteAngleOffset;
    [SerializeField] private int _sortingOrder = 10;

    [Header("Fall")]
    [SerializeField] private float _fallDistance = 6f;
    [SerializeField] private float _fallAngle = 15f;
    [SerializeField] private float _fallDuration = 0.25f;
    [SerializeField] private float _spawnInterval = 0.05f;

    [Header("Stuck")]
    [SerializeField] private float _stuckDuration = 0.15f;
    [SerializeField] private float _fadeDuration = 0.1f;

    private readonly SkillEffectPool _effectPool = new SkillEffectPool(EffectName);

    private CancellationTokenSource _rainCts;

    protected override string SkillId
    {
        get { return SkillIds.ArrowRain; }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CancelRains();
    }

    protected override void OnDestroy()
    {
        _effectPool.Dispose();
        base.OnDestroy();
    }

    protected override void Execute(Block target)
    {
        PlaySfx(SfxIds.ArrowRain);

        List<Block> candidates = ListPool<Block>.Get();
        candidates.AddRange(FindAliveInRadius(transform.position, Range));

        if (_rainCts == null)
        {
            _rainCts = new CancellationTokenSource();
        }

        RainAsync(candidates, ViewModel.HitCount, Damage, GetFallDirection(), _rainCts.Token).Forget();
    }

    private async UniTaskVoid RainAsync(List<Block> candidates, int hitCount, double damage, Vector2 fallDirection, CancellationToken token)
    {
        int pickedCount = 0;
        int spawnedCount = 0;
        float elapsed = 0f;

        try
        {
            while (true)
            {
                while (spawnedCount < hitCount && elapsed >= spawnedCount * _spawnInterval)
                {
                    Block block = PickAlive(candidates, ref pickedCount);

                    if (block == null) { return; }

                    ArrowAsync(block, fallDirection, damage, token).Forget();
                    spawnedCount++;
                }

                if (spawnedCount >= hitCount) { return; }

                bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

                if (isCanceled) { return; }

                elapsed += Time.deltaTime;
            }
        }
        finally
        {
            ListPool<Block>.Release(candidates);
        }
    }

    private static Block PickAlive(List<Block> candidates, ref int pickedCount)
    {
        while (pickedCount < candidates.Count)
        {
            int pick = Random.Range(pickedCount, candidates.Count);
            Block block = candidates[pick];

            candidates[pick] = candidates[pickedCount];
            candidates[pickedCount] = block;
            pickedCount++;

            if (block != null && block.IsAlive) { return block; }
        }

        return null;
    }

    private async UniTaskVoid ArrowAsync(Block block, Vector2 fallDirection, double damage, CancellationToken token)
    {
        Vector2 destination = block.transform.position;
        Vector2 start = destination - fallDirection * _fallDistance;
        float angle = Mathf.Atan2(fallDirection.y, fallDirection.x) * Mathf.Rad2Deg + _spriteAngleOffset;
        SpriteRenderer arrow = _effectPool.Get(_arrowSprite, start, angle, _arrowScale, _sortingOrder);

        try
        {
            bool isArrived = await FallAsync(arrow, start, destination, token);

            if (!isArrived) { return; }

            DamageBlock(block, damage);

            bool isCanceled = await WaitAsync(_stuckDuration, token);

            if (isCanceled) { return; }

            await FadeOutAsync(arrow, token);
        }
        finally
        {
            _effectPool.Release(arrow);
        }
    }

    private async UniTask<bool> FallAsync(SpriteRenderer arrow, Vector2 start, Vector2 destination, CancellationToken token)
    {
        float progress = 0f;

        while (true)
        {
            progress = GetNextProgress(progress, _fallDuration);

            if (arrow != null)
            {
                arrow.transform.position = Vector2.Lerp(start, destination, progress);
            }

            if (progress >= 1f) { return true; }

            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return false; }
        }
    }

    private async UniTask FadeOutAsync(SpriteRenderer arrow, CancellationToken token)
    {
        if (arrow == null || _fadeDuration <= 0f) { return; }

        Color color = arrow.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled || arrow == null) { return; }

            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsed / _fadeDuration);
            arrow.color = color;
        }
    }

    private static async UniTask<bool> WaitAsync(float duration, CancellationToken token)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            bool isCanceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return true; }

            elapsed += Time.deltaTime;
        }

        return token.IsCancellationRequested;
    }

    private static float GetNextProgress(float progress, float duration)
    {
        if (duration <= 0f) { return 1f; }

        return Mathf.Min(1f, progress + Time.deltaTime / duration);
    }

    private Vector2 GetFallDirection()
    {
        float radian = _fallAngle * Mathf.Deg2Rad;

        return new Vector2(Mathf.Sin(radian), -Mathf.Cos(radian));
    }

    private void CancelRains()
    {
        if (_rainCts == null) { return; }

        _rainCts.Cancel();
        _rainCts.Dispose();
        _rainCts = null;
    }
}
