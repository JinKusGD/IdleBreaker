using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    private const float MaxFrameDelta = 1f / 30f;

    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioSource _uiSource;

    [SerializeField, Min(0f)] private float _bgmFadeDuration = 0.5f;

    [SerializeField, Range(0f, 1f)] private float _bgmBaseVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float _sfxBaseVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float _uiBaseVolume = 0.25f;

    private float _bgmVolume = 1f;
    private float _sfxVolume = 1f;
    private float _bgmFadeRatio = 1f;
    private int _bgmFadeVersion;

    public float BgmFadeDuration
    {
        get { return _bgmFadeDuration; }
    }

    public bool TryInitialize()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_bgmSource, nameof(_bgmSource), this);
        hasAllReferences &= UnityUtility.CheckReference(_sfxSource, nameof(_sfxSource), this);
        hasAllReferences &= UnityUtility.CheckReference(_uiSource, nameof(_uiSource), this);

        if (!hasAllReferences) { return false; }

        _bgmSource.playOnAwake = false;
        _bgmSource.loop = true;

        _sfxSource.playOnAwake = false;
        _sfxSource.loop = false;

        _uiSource.playOnAwake = false;
        _uiSource.loop = false;

        return true;
    }

    public void PlayBgm(AudioClip clip)
    {
        if (_bgmSource.clip == clip && _bgmSource.isPlaying) { return; }

        StopBgmFade();
        SetBgmFadeRatio(0f);

        _bgmSource.clip = clip;
        _bgmSource.Play();
    }

    public void StopBgm()
    {
        StopBgmFade();

        _bgmSource.Stop();
        _bgmSource.clip = null;
    }

    public UniTask FadeOutBgmAsync(float duration, CancellationToken token)
    {
        if (!_bgmSource.isPlaying)
        {
            StopBgmFade();
            SetBgmFadeRatio(0f);

            return UniTask.CompletedTask;
        }

        return FadeBgmAsync(0f, duration, token);
    }

    public UniTask FadeInBgmAsync(float duration, CancellationToken token)
    {
        return FadeBgmAsync(1f, duration, token);
    }

    public void PlaySfx(AudioClip clip, float volumeScale)
    {
        _sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void PlayUiSfx(AudioClip clip, float volumeScale)
    {
        _uiSource.PlayOneShot(clip, volumeScale);
    }

    public void SetBgmVolume(float volume)
    {
        _bgmVolume = volume;
        ApplyBgmVolume();
    }

    public void SetSfxVolume(float volume)
    {
        _sfxVolume = volume;
        ApplySfxVolume();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || _bgmSource == null || _sfxSource == null || _uiSource == null) { return; }

        ApplyBgmVolume();
        ApplySfxVolume();
    }

    private async UniTask FadeBgmAsync(float target, float duration, CancellationToken token)
    {
        _bgmFadeVersion++;
        int fadeVersion = _bgmFadeVersion;
        float start = _bgmFadeRatio;

        if (start == target) { return; }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            if (fadeVersion != _bgmFadeVersion) { return; }

            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxFrameDelta);
            SetBgmFadeRatio(Mathf.Lerp(start, target, elapsed / duration));
        }

        SetBgmFadeRatio(target);
    }

    private void StopBgmFade()
    {
        _bgmFadeVersion++;
    }

    private void SetBgmFadeRatio(float fadeRatio)
    {
        _bgmFadeRatio = fadeRatio;
        ApplyBgmVolume();
    }

    private void ApplyBgmVolume()
    {
        _bgmSource.volume = _bgmBaseVolume * ToCurvedVolume(_bgmVolume) * _bgmFadeRatio;
    }

    private void ApplySfxVolume()
    {
        float curvedVolume = ToCurvedVolume(_sfxVolume);

        _sfxSource.volume = _sfxBaseVolume * curvedVolume;
        _uiSource.volume = _uiBaseVolume * curvedVolume;
    }

    private static float ToCurvedVolume(float volume)
    {
        return volume * volume;
    }
}
