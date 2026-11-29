using System;
using System.ComponentModel;

public class SettingsPopupViewModel : INotifyPropertyChanged, IDisposable
{
    private static readonly PropertyChangedEventArgs BgmVolumeChangedArgs = new PropertyChangedEventArgs(nameof(BgmVolume));
    private static readonly PropertyChangedEventArgs SfxVolumeChangedArgs = new PropertyChangedEventArgs(nameof(SfxVolume));

    private AudioSettingsModel _audioSettingsModel;

    public event PropertyChangedEventHandler PropertyChanged;

    public float BgmVolume
    {
        get
        {
            if (_audioSettingsModel == null) { return 0f; }

            return _audioSettingsModel.BgmVolume;
        }
    }

    public float SfxVolume
    {
        get
        {
            if (_audioSettingsModel == null) { return 0f; }

            return _audioSettingsModel.SfxVolume;
        }
    }

    public SettingsPopupViewModel()
    {
        _audioSettingsModel = ModelManager.Instance.AudioSettingsModel;
        _audioSettingsModel.PropertyChanged += OnAudioSettingsModelPropertyChanged;
    }

    public void SetBgmVolume(float volume)
    {
        if (_audioSettingsModel == null) { return; }

        _audioSettingsModel.SetBgmVolume(volume);
    }

    public void SetSfxVolume(float volume)
    {
        if (_audioSettingsModel == null) { return; }

        _audioSettingsModel.SetSfxVolume(volume);
    }

    public void Dispose()
    {
        if (_audioSettingsModel != null)
        {
            _audioSettingsModel.PropertyChanged -= OnAudioSettingsModelPropertyChanged;
            _audioSettingsModel = null;
        }

        PropertyChanged = null;
    }

    private void OnAudioSettingsModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AudioSettingsModel.BgmVolume))
        {
            PropertyChanged?.Invoke(this, BgmVolumeChangedArgs);
        }
        else if (e.PropertyName == nameof(AudioSettingsModel.SfxVolume))
        {
            PropertyChanged?.Invoke(this, SfxVolumeChangedArgs);
        }
    }
}
