using System.ComponentModel;
using UnityEngine;

public class AudioSettingsModel : ObservableModel
{
    private static readonly PropertyChangedEventArgs BgmVolumeChangedArgs = new PropertyChangedEventArgs(nameof(BgmVolume));
    private static readonly PropertyChangedEventArgs SfxVolumeChangedArgs = new PropertyChangedEventArgs(nameof(SfxVolume));

    private float _bgmVolume = AudioDefaults.Volume;
    private float _sfxVolume = AudioDefaults.Volume;

    public float BgmVolume
    {
        get { return _bgmVolume; }
        private set { SetProperty(ref _bgmVolume, value, BgmVolumeChangedArgs); }
    }

    public float SfxVolume
    {
        get { return _sfxVolume; }
        private set { SetProperty(ref _sfxVolume, value, SfxVolumeChangedArgs); }
    }

    public void SetBgmVolume(float volume)
    {
        BgmVolume = Mathf.Clamp01(volume);
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);
    }

    public void Load(float bgmVolume, float sfxVolume)
    {
        SetBgmVolume(bgmVolume);
        SetSfxVolume(sfxVolume);
    }
}
