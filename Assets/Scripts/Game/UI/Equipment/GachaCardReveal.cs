using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GachaCardReveal : MonoBehaviour
{
    private const float MaxFrameDelta = 1f / 30f;
    private const float ShakeFadeRatio = 0.5f;

    [SerializeField] private RectTransform _card;
    [SerializeField] private GameObject _back;
    [SerializeField] private Image _glowImage;

    [SerializeField, Min(0f)] private float _flipSeconds = 0.2f;
    [SerializeField, Min(0f)] private float _rareShakeSeconds = 0.25f;
    [SerializeField, Min(0f)] private float _uniqueShakeSeconds = 0.5f;
    [SerializeField, Min(0f)] private float _shakeAngle = 8f;
    [SerializeField, Min(0f)] private float _shakeFrequency = 30f;
    [SerializeField, Min(1f)] private float _uniquePunchScale = 1.2f;
    [SerializeField, Min(0f)] private float _punchSeconds = 0.2f;

    private bool _isInitialized;
    private bool _hasAllReferences;
    private EquipmentGrade _grade;

    private void Awake()
    {
        Initialize();
    }

    public void Prepare(EquipmentGrade grade)
    {
        Initialize();

        _grade = grade;

        if (!_hasAllReferences) { return; }

        ResetTransform();
        _back.SetActive(true);
        _glowImage.gameObject.SetActive(false);
    }

    public void ShowImmediately()
    {
        Initialize();

        if (!_hasAllReferences) { return; }

        ResetTransform();
        _back.SetActive(false);
        SetGlow(_grade);
    }

    public async UniTask PlayAsync(CancellationToken token)
    {
        Initialize();

        if (!_hasAllReferences) { return; }

        try
        {
            float shakeSeconds = GetShakeSeconds(_grade);

            if (shakeSeconds > 0f)
            {
                SetGlow(_grade);
                await ShakeAsync(shakeSeconds, token);
            }

            await ScaleXAsync(1f, 0f, _flipSeconds * 0.5f, token);
            _back.SetActive(false);
            SetGlow(_grade);
            await ScaleXAsync(0f, 1f, _flipSeconds * 0.5f, token);

            if (_grade == EquipmentGrade.Unique)
            {
                await PunchAsync(token);
            }
        }
        finally
        {
            ResetTransform();
        }
    }

    private void Initialize()
    {
        if (_isInitialized) { return; }

        _isInitialized = true;

        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_card, nameof(_card), this);
        hasAllReferences &= UnityUtility.CheckReference(_back, nameof(_back), this);
        hasAllReferences &= UnityUtility.CheckReference(_glowImage, nameof(_glowImage), this);

        _hasAllReferences = hasAllReferences;
    }

    private float GetShakeSeconds(EquipmentGrade grade)
    {
        switch (grade)
        {
            case EquipmentGrade.Rare:
                return _rareShakeSeconds;
            case EquipmentGrade.Unique:
                return _uniqueShakeSeconds;
            default:
                return 0f;
        }
    }

    private static bool IsHighlighted(EquipmentGrade grade)
    {
        return grade == EquipmentGrade.Rare || grade == EquipmentGrade.Unique;
    }

    private void SetGlow(EquipmentGrade grade)
    {
        bool isHighlighted = IsHighlighted(grade);

        _glowImage.gameObject.SetActive(isHighlighted);

        if (isHighlighted)
        {
            _glowImage.color = EquipmentDisplay.GetGradeColor(grade);
        }
    }

    private void ResetTransform()
    {
        _card.localScale = Vector3.one;
        _card.localRotation = Quaternion.identity;
    }

    private async UniTask ShakeAsync(float duration, CancellationToken token)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxFrameDelta);

            float strength = 1f - Mathf.Clamp01(elapsed / duration) * ShakeFadeRatio;
            float angle = Mathf.Sin(elapsed * _shakeFrequency) * _shakeAngle * strength;

            _card.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        _card.localRotation = Quaternion.identity;
    }

    private async UniTask ScaleXAsync(float from, float to, float duration, CancellationToken token)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxFrameDelta);
            SetScaleX(Mathf.Lerp(from, to, elapsed / duration));
        }

        SetScaleX(to);
    }

    private async UniTask PunchAsync(CancellationToken token)
    {
        float elapsed = 0f;

        while (elapsed < _punchSeconds)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxFrameDelta);

            float t = Mathf.Clamp01(elapsed / _punchSeconds);
            float scale = Mathf.Lerp(1f, _uniquePunchScale, Mathf.Sin(t * Mathf.PI));

            _card.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private void SetScaleX(float scaleX)
    {
        _card.localScale = new Vector3(scaleX, 1f, 1f);
    }
}
