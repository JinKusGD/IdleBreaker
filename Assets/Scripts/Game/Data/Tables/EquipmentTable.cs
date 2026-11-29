using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class EquipmentTable
{
    private const string Tag = "EquipmentTable";
    private const string UnitName = "장비";

    private readonly Dictionary<string, EquipmentData> _dataById = new Dictionary<string, EquipmentData>(StringComparer.OrdinalIgnoreCase);
    private readonly List<EquipmentData> _all = new List<EquipmentData>();

    public IReadOnlyList<EquipmentData> All
    {
        get { return _all; }
    }

    public async UniTask LoadAsync(CancellationToken token)
    {
        _dataById.Clear();
        _all.Clear();

        List<EquipmentData> rows = await JsonTableLoader.LoadAsync<EquipmentData>(AddressKeys.Data.EquipmentTable, Tag, DescribeRow, token);

        RegisterRows(rows);
        CheckGachaPool();
        await LoadIconsAsync(token);
    }

    public bool TryGetById(string id, out EquipmentData data)
    {
        data = null;

        if (string.IsNullOrEmpty(id)) { return false; }

        return _dataById.TryGetValue(id, out data);
    }

    public void GetCandidates(EquipmentSlot slot, EquipmentGrade grade, List<EquipmentData> results)
    {
        results.Clear();

        foreach (EquipmentData data in _all)
        {
            if (data.Slot == slot && data.Grade == grade)
            {
                results.Add(data);
            }
        }
    }

    private void RegisterRows(List<EquipmentData> rows)
    {
        foreach (EquipmentData data in rows)
        {
            TryRegister(data);
        }

        TableChecks.CheckNotEmpty(_dataById.Count, rows.Count, Tag, UnitName);
    }

    private void TryRegister(EquipmentData data)
    {
        if (!_dataById.TryAdd(data.Id, data))
        {
            DebugUtility.LogError($"[{Tag}] {DescribeRow(data)} 제외됨: Id 중복");
            return;
        }

        _all.Add(data);
    }

    private void CheckGachaPool()
    {
        List<EquipmentData> candidates = new List<EquipmentData>();

        foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
        {
            foreach (EquipmentGrade grade in Enum.GetValues(typeof(EquipmentGrade)))
            {
                GetCandidates(slot, grade, candidates);

                if (candidates.Count == 0)
                {
                    DebugUtility.LogError($"[{Tag}] {slot} {grade} 장비가 없습니다.");
                }
            }
        }
    }

    private UniTask LoadIconsAsync(CancellationToken token)
    {
        List<UniTask> loadTasks = new List<UniTask>(_all.Count);

        foreach (EquipmentData data in _all)
        {
            loadTasks.Add(LoadIconAsync(data, token));
        }

        return UniTask.WhenAll(loadTasks);
    }

    private static async UniTask LoadIconAsync(EquipmentData data, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(data.Icon))
        {
            DebugUtility.LogWarning($"[{Tag}] {DescribeRow(data)}: Icon이 비어 있어 기본 아이콘을 씁니다.");
            return;
        }

        string address = data.IconAddress;

        try
        {
            data.IconSprite = await Addressables.LoadAssetAsync<Sprite>(address).ToUniTask(cancellationToken: token);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            data.IconSprite = null;
            DebugUtility.LogWarning($"[{Tag}] {DescribeRow(data)}: Addressable '{address}' 아이콘 로드 실패. 기본 아이콘을 씁니다. {exception.Message}");
            return;
        }

        if (data.IconSprite == null)
        {
            DebugUtility.LogWarning($"[{Tag}] {DescribeRow(data)}: Addressable '{address}' 아이콘이 없어 기본 아이콘을 씁니다.");
        }
    }

    private static string DescribeRow(EquipmentData data)
    {
        return $"장비 '{data.Id}'";
    }
}
