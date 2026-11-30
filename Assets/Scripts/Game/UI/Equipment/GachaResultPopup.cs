using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaResultPopup : UIView
{
    private const string Tag = "GachaResultPopup";
    private const string ConfirmText = "확인";
    private const string RevealAllText = "전부 보기";

    [SerializeField] private EquipmentItemListView _itemList;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private TMP_Text _confirmLabel;
    [SerializeField, Min(0f)] private float _revealIntervalSeconds = 0.05f;

    private readonly List<GachaCardReveal> _reveals = new List<GachaCardReveal>();

    private CancellationTokenSource _revealCts;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_itemList, nameof(_itemList), this);
        hasAllReferences &= UnityUtility.CheckReference(_confirmButton, nameof(_confirmButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_confirmLabel, nameof(_confirmLabel), this);

        if (!hasAllReferences) { return false; }

        _confirmButton.onClick.AddListener(OnConfirmClicked);

        return true;
    }

    protected override void OnShow()
    {
        transform.SetAsLastSibling();
    }

    protected override void OnHide()
    {
        CancelReveal();
        _reveals.Clear();
        _itemList.SetItems(null, null);
    }

    private void OnDestroy()
    {
        if (_confirmButton != null)
        {
            _confirmButton.onClick.RemoveListener(OnConfirmClicked);
        }

        CancelReveal();
    }

    public void Setup(IReadOnlyList<EquipmentItem> results)
    {
        if (results == null || results.Count == 0)
        {
            Hide();
            return;
        }

        CancelReveal();
        _itemList.SetItems(results, null);
        PrepareReveals();

        _revealCts = new CancellationTokenSource();
        _confirmLabel.text = RevealAllText;
        RevealAsync(_revealCts.Token).Forget();
    }

    private void OnConfirmClicked()
    {
        if (_revealCts != null)
        {
            RevealAll();
            return;
        }

        Hide();
    }

    private void PrepareReveals()
    {
        _reveals.Clear();

        bool hasMissingReveal = false;
        int count = _itemList.ActiveCount;

        for (int i = 0; i < count; i++)
        {
            EquipmentItemView view = _itemList.GetView(i);

            if (view == null || view.Item == null) { continue; }

            GachaCardReveal reveal = view.GetComponent<GachaCardReveal>();

            if (reveal == null)
            {
                hasMissingReveal = true;
                continue;
            }

            reveal.Prepare(view.Item.Data.Grade);
            _reveals.Add(reveal);
        }

        if (hasMissingReveal)
        {
            DebugUtility.LogWarning($"[{Tag}] 카드 프리팹에 {nameof(GachaCardReveal)}가 없어 연출 없이 보여줍니다.");
        }
    }

    private async UniTaskVoid RevealAsync(CancellationToken token)
    {
        for (int i = 0; i < _reveals.Count; i++)
        {
            bool isCanceled = await _reveals[i].PlayAsync(token).SuppressCancellationThrow();

            if (isCanceled) { return; }

            if (i == _reveals.Count - 1) { break; }

            isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(_revealIntervalSeconds), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, token).SuppressCancellationThrow();

            if (isCanceled) { return; }
        }

        if (token.IsCancellationRequested) { return; }

        FinishReveal();
    }

    private void RevealAll()
    {
        CancelReveal();

        foreach (GachaCardReveal reveal in _reveals)
        {
            reveal.ShowImmediately();
        }

        FinishReveal();
    }

    private void FinishReveal()
    {
        CancelReveal();
        _confirmLabel.text = ConfirmText;
    }

    private void CancelReveal()
    {
        if (_revealCts == null) { return; }

        _revealCts.Cancel();
        _revealCts.Dispose();
        _revealCts = null;
    }
}
