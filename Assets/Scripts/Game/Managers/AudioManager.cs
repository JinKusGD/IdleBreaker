using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

public class AudioManager : MonoBehaviour
{
    private const string Tag = "AudioManager";

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioController _controller;

    private readonly Dictionary<string, AudioClip> _sfxClips = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);

    private AsyncOperationHandle<IList<AudioClip>> _sfxHandle;
    private AsyncOperationHandle<AudioClip> _bgmHandle;

    private CancellationTokenSource _bgmCts;

    private AudioSettingsModel _audioSettingsModel;

    private string _currentBgmId;
    private int _bgmLoadingCount;
    private bool _isReady;

    public float BgmFadeSeconds
    {
        get
        {
            if (!_isReady) { return 0f; }

            return _controller.BgmFadeDuration;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _isReady = UnityUtility.CheckReference(_controller, nameof(_controller), this) && _controller.TryInitialize();

        BindAudioSettings();
    }

    private void OnDestroy()
    {
        if (Instance != this) { return; }

        UnbindAudioSettings();
        CancelBgmRequest();
        StopBgmImmediately();
        ReleaseSfx();
        Instance = null;
    }

    public async UniTask PreloadSfxAsync(CancellationToken token)
    {
        if (_sfxHandle.IsValid()) { return; }

        AsyncOperationHandle<IList<IResourceLocation>> locationHandle = Addressables.LoadResourceLocationsAsync(AddressKeys.Labels.Sfx, typeof(AudioClip));

        try
        {
            IList<IResourceLocation> locations = await locationHandle.ToUniTask();

            if (locations == null || locations.Count == 0)
            {
                DebugUtility.LogWarning($"[{Tag}] '{AddressKeys.Labels.Sfx}' 라벨이 붙은 효과음이 없습니다.");
                return;
            }

            await LoadSfxClipsAsync(locations, token);
        }
        finally
        {
            ReleaseHandle(locationHandle);
        }
    }

    public void PlaySfx(string sfxId, float volumeScale = 1f)
    {
        if (!TryGetSfxClip(sfxId, out AudioClip clip)) { return; }

        _controller.PlaySfx(clip, volumeScale);
    }

    public void PlayUiSfx(string sfxId, float volumeScale = 1f)
    {
        if (!TryGetSfxClip(sfxId, out AudioClip clip)) { return; }

        _controller.PlayUiSfx(clip, volumeScale);
    }

    private bool TryGetSfxClip(string sfxId, out AudioClip clip)
    {
        clip = null;

        if (!_isReady) { return false; }

        if (string.IsNullOrEmpty(sfxId))
        {
            DebugUtility.LogWarning($"[{Tag}] 효과음 이름이 비어 있습니다.");
            return false;
        }

        if (!_sfxClips.TryGetValue(sfxId, out clip))
        {
            DebugUtility.LogWarning($"[{Tag}] 효과음 '{sfxId}' 이(가) 로드되지 않았습니다.");
            return false;
        }

        return true;
    }

    private async UniTask LoadSfxClipsAsync(IList<IResourceLocation> locations, CancellationToken token)
    {
        AsyncOperationHandle<IList<AudioClip>> handle = Addressables.LoadAssetsAsync<AudioClip>(locations, null);
        IList<AudioClip> clips = null;

        try
        {
            clips = await handle.ToUniTask();
        }
        catch (Exception e)
        {
            DebugUtility.LogError($"[{Tag}] 효과음을 불러오지 못했습니다: {e.Message}");
        }

        if (clips == null || this == null || token.IsCancellationRequested)
        {
            ReleaseHandle(handle);
            return;
        }

        _sfxHandle = handle;

        foreach (AudioClip clip in clips)
        {
            if (clip == null) { continue; }

            if (_sfxClips.ContainsKey(clip.name))
            {
                DebugUtility.LogWarning($"[{Tag}] 효과음 이름 '{clip.name}' 이(가) 겹쳐 나중 것으로 덮어씁니다.");
            }

            _sfxClips[clip.name] = clip;
        }
    }

    private void ReleaseSfx()
    {
        _sfxClips.Clear();
        ReleaseHandle(_sfxHandle);
        _sfxHandle = default;
    }

    public async UniTask PlayBgmAsync(string bgmId)
    {
        float fadeSeconds = BgmFadeSeconds;

        if (!await PrepareBgmAsync(bgmId, fadeSeconds)) { return; }

        await FadeInBgmAsync(fadeSeconds);
    }

    public async UniTask<bool> PrepareBgmAsync(string bgmId, float fadeOutSeconds)
    {
        if (!_isReady) { return false; }

        if (string.IsNullOrEmpty(bgmId))
        {
            await StopBgmAsync(fadeOutSeconds);
            return false;
        }

        if (string.Equals(_currentBgmId, bgmId, StringComparison.OrdinalIgnoreCase))
        {
            return await WaitForSameBgmAsync(bgmId);
        }

        _currentBgmId = bgmId;
        CancellationToken token = RestartBgmRequest();

        string address = AddressKeys.Audio.BgmPrefix + bgmId;
        AsyncOperationHandle<AudioClip> handle = Addressables.LoadAssetAsync<AudioClip>(address);

        _bgmLoadingCount++;

        try
        {
            UniTask fadeOutTask = _controller.FadeOutBgmAsync(fadeOutSeconds, token);
            AudioClip clip = await LoadBgmClipAsync(handle, address);

            try
            {
                await fadeOutTask;
            }
            catch (OperationCanceledException)
            {
                ReleaseHandle(handle);
                return false;
            }

            if (token.IsCancellationRequested)
            {
                ReleaseHandle(handle);
                return false;
            }

            if (clip == null)
            {
                ReleaseHandle(handle);
                _currentBgmId = null;
                StopBgmImmediately();
                return false;
            }

            SwapBgm(handle, clip);
            return true;
        }
        finally
        {
            _bgmLoadingCount--;
        }
    }

    public async UniTask FadeInBgmAsync(float fadeInSeconds)
    {
        if (!_isReady || _bgmCts == null) { return; }

        CancellationToken token = _bgmCts.Token;

        try
        {
            await _controller.FadeInBgmAsync(fadeInSeconds, token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void StopBgm()
    {
        StopBgmAsync(BgmFadeSeconds).Forget();
    }

    public async UniTask StopBgmAsync(float fadeOutSeconds)
    {
        _currentBgmId = null;

        if (!_isReady)
        {
            StopBgmImmediately();
            return;
        }

        CancellationToken token = RestartBgmRequest();

        try
        {
            await _controller.FadeOutBgmAsync(fadeOutSeconds, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        StopBgmImmediately();
    }

    private async UniTask<bool> WaitForSameBgmAsync(string bgmId)
    {
        CancellationToken token = this.GetCancellationTokenOnDestroy();

        try
        {
            while (_bgmLoadingCount > 0)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        catch (OperationCanceledException)
        {
            return false;
        }

        return _bgmHandle.IsValid() && string.Equals(_currentBgmId, bgmId, StringComparison.OrdinalIgnoreCase);
    }

    private void SwapBgm(AsyncOperationHandle<AudioClip> handle, AudioClip clip)
    {
        AsyncOperationHandle<AudioClip> previousHandle = _bgmHandle;

        _bgmHandle = handle;
        _controller.PlayBgm(clip);
        ReleaseHandle(previousHandle);
    }

    private static async UniTask<AudioClip> LoadBgmClipAsync(AsyncOperationHandle<AudioClip> handle, string address)
    {
        try
        {
            return await handle.ToUniTask();
        }
        catch (Exception e)
        {
            DebugUtility.LogError($"[{Tag}] BGM '{address}' 을(를) 불러오지 못했습니다: {e.Message}");
            return null;
        }
    }

    private void StopBgmImmediately()
    {
        if (_isReady)
        {
            _controller.StopBgm();
        }

        ReleaseHandle(_bgmHandle);
        _bgmHandle = default;
    }

    private CancellationToken RestartBgmRequest()
    {
        CancelBgmRequest();

        _bgmCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

        return _bgmCts.Token;
    }

    private void CancelBgmRequest()
    {
        if (_bgmCts == null) { return; }

        _bgmCts.Cancel();
        _bgmCts.Dispose();
        _bgmCts = null;
    }

    private void BindAudioSettings()
    {
        _audioSettingsModel = ModelManager.Instance.AudioSettingsModel;
        _audioSettingsModel.PropertyChanged += OnAudioSettingsChanged;

        ApplyBgmVolume();
        ApplySfxVolume();
    }

    private void UnbindAudioSettings()
    {
        if (_audioSettingsModel == null) { return; }

        _audioSettingsModel.PropertyChanged -= OnAudioSettingsChanged;
        _audioSettingsModel = null;
    }

    private void OnAudioSettingsChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AudioSettingsModel.BgmVolume))
        {
            ApplyBgmVolume();
        }
        else if (e.PropertyName == nameof(AudioSettingsModel.SfxVolume))
        {
            ApplySfxVolume();
        }
    }

    private void ApplyBgmVolume()
    {
        if (!_isReady) { return; }

        _controller.SetBgmVolume(_audioSettingsModel.BgmVolume);
    }

    private void ApplySfxVolume()
    {
        if (!_isReady) { return; }

        _controller.SetSfxVolume(_audioSettingsModel.SfxVolume);
    }

    private static void ReleaseHandle<T>(AsyncOperationHandle<T> handle)
    {
        if (handle.IsValid())
        {
            Addressables.Release(handle);
        }
    }
}
