using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPopup : UIView
{
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Button _closeButton;

    private SettingsPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_bgmSlider, nameof(_bgmSlider), this);
        hasAllReferences &= UnityUtility.CheckReference(_sfxSlider, nameof(_sfxSlider), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);

        if (!hasAllReferences) { return false; }

        _bgmSlider.minValue = 0f;
        _bgmSlider.maxValue = 1f;
        _sfxSlider.minValue = 0f;
        _sfxSlider.maxValue = 1f;

        _bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);
        _sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        _closeButton.onClick.AddListener(Hide);

        return true;
    }

    protected override void OnShow()
    {
        BindViewModel();
        RefreshAll();
    }

    protected override void OnHide()
    {
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_bgmSlider != null)
        {
            _bgmSlider.onValueChanged.RemoveListener(OnBgmSliderChanged);
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.onValueChanged.RemoveListener(OnSfxSliderChanged);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        ReleaseViewModel();
    }

    private void BindViewModel()
    {
        ReleaseViewModel();

        _viewModel = new SettingsPopupViewModel();
        _viewModel.PropertyChanged += OnPropertyChanged;
    }

    private void ReleaseViewModel()
    {
        if (_viewModel == null) { return; }

        _viewModel.PropertyChanged -= OnPropertyChanged;
        _viewModel.Dispose();
        _viewModel = null;
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SettingsPopupViewModel.BgmVolume))
        {
            RefreshBgmSlider();
        }
        else if (e.PropertyName == nameof(SettingsPopupViewModel.SfxVolume))
        {
            RefreshSfxSlider();
        }
    }

    private void RefreshAll()
    {
        RefreshBgmSlider();
        RefreshSfxSlider();
    }

    private void RefreshBgmSlider()
    {
        _bgmSlider.SetValueWithoutNotify(_viewModel.BgmVolume);
    }

    private void RefreshSfxSlider()
    {
        _sfxSlider.SetValueWithoutNotify(_viewModel.SfxVolume);
    }

    private void OnBgmSliderChanged(float value)
    {
        if (_viewModel == null) { return; }

        _viewModel.SetBgmVolume(value);
    }

    private void OnSfxSliderChanged(float value)
    {
        if (_viewModel == null) { return; }

        _viewModel.SetSfxVolume(value);
    }
}
