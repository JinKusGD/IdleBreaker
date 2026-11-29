using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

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

        foreach (EquipmentData data in rows)
        {
            TryRegister(data);
        }

        TableChecks.CheckNotEmpty(_dataById.Count, rows.Count, Tag, UnitName);
        CheckGachaPool();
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

    private static string DescribeRow(EquipmentData data)
    {
        return $"장비 '{data.Id}'";
    }
}
