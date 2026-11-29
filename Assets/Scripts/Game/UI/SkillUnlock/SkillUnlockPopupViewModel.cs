using System.Collections.Generic;
using UnityEngine;

public class SkillUnlockPopupViewModel
{
    private const string MessageFormat = "획득할 스킬을 선택하세요\n비용 {0} 골드";
    private const string SlotFullMessage = "스킬 슬롯이 가득 찼습니다";
    private const string NotEnoughGoldMessage = "골드가 부족합니다";

    public IReadOnlyList<string> Candidates
    {
        get { return SkillUnlockService.GetCandidates(); }
    }

    public string MessageText
    {
        get { return string.Format(MessageFormat, NumberUtility.Format(SkillUnlockService.Cost)); }
    }

    public string FailReasonText
    {
        get
        {
            if (!SkillUnlockService.HasEmptySlot) { return SlotFullMessage; }

            return NotEnoughGoldMessage;
        }
    }

    public Sprite GetIcon(string skillId)
    {
        SkillData data;

        if (!DataManager.Instance.Skills.TryGetById(skillId, out data)) { return null; }

        return data.IconSprite;
    }

    public string GetName(string skillId)
    {
        SkillData data;

        if (!DataManager.Instance.Skills.TryGetById(skillId, out data)) { return skillId; }

        return data.Name;
    }

    public bool Unlock(string skillId)
    {
        return SkillUnlockService.TryUnlock(skillId);
    }
}
