using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentItemListView : MonoBehaviour
{
    [SerializeField] private EquipmentItemView _itemPrefab;
    [SerializeField] private Transform _itemRoot;

    private readonly List<EquipmentItemView> _views = new List<EquipmentItemView>();

    private bool _isInitialized;
    private bool _hasAllReferences;

    public int ActiveCount { get; private set; }

    public event Action<EquipmentItem> ItemClicked;

    private void Awake()
    {
        Initialize();
    }

    private void OnDestroy()
    {
        foreach (EquipmentItemView view in _views)
        {
            if (view != null)
            {
                view.Clicked -= OnItemClicked;
            }
        }

        ItemClicked = null;
    }

    public void SetItems(IReadOnlyList<EquipmentItem> items, IEquipmentItemState state)
    {
        Initialize();

        if (!_hasAllReferences) { return; }

        int count = items == null ? 0 : items.Count;

        EnsureViewCount(count);

        ActiveCount = 0;

        for (int i = 0; i < _views.Count; i++)
        {
            EquipmentItemView view = _views[i];
            EquipmentItem item = i < count ? items[i] : null;

            if (item == null)
            {
                view.Clear();
                view.gameObject.SetActive(false);
                continue;
            }

            view.gameObject.SetActive(true);
            view.Bind(item, IsEquipped(state, item), IsSelected(state, item));
            ActiveCount++;
        }
    }

    public EquipmentItemView GetView(int index)
    {
        int activeIndex = 0;

        foreach (EquipmentItemView view in _views)
        {
            if (!view.gameObject.activeSelf) { continue; }

            if (activeIndex == index)
            {
                return view;
            }

            activeIndex++;
        }

        return null;
    }

    public void RefreshStates(IEquipmentItemState state)
    {
        foreach (EquipmentItemView view in _views)
        {
            if (!view.gameObject.activeSelf || view.Item == null) { continue; }

            view.SetState(IsEquipped(state, view.Item), IsSelected(state, view.Item));
        }
    }


    private void Initialize()
    {
        if (_isInitialized) { return; }

        _isInitialized = true;

        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_itemPrefab, nameof(_itemPrefab), this);
        hasAllReferences &= UnityUtility.CheckReference(_itemRoot, nameof(_itemRoot), this);

        _hasAllReferences = hasAllReferences;
    }

    private void EnsureViewCount(int count)
    {
        while (_views.Count < count)
        {
            EquipmentItemView view = Instantiate(_itemPrefab, _itemRoot, false);

            view.Clicked += OnItemClicked;
            _views.Add(view);
        }
    }

    private static bool IsEquipped(IEquipmentItemState state, EquipmentItem item)
    {
        return state != null && state.IsEquipped(item);
    }

    private static bool IsSelected(IEquipmentItemState state, EquipmentItem item)
    {
        return state != null && state.IsSelected(item);
    }

    private void OnItemClicked(EquipmentItem item)
    {
        ItemClicked?.Invoke(item);
    }
}
