using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    public int Chapter = 1;
    public int Stage = 1;
    public StageSaveData StageSave = new StageSaveData();

    public double Gold;
    public double EarnedGold;
    public int ManaStone;
    public RebirthSaveData Rebirth;

    public long LastSaveUtcTicks;

    public int MaxSkillCount;
    public List<SkillSaveData> SkillLevels;

    public float BgmVolume = AudioDefaults.Volume;
    public float SfxVolume = AudioDefaults.Volume;

    public EquipmentSaveData Equipment;

    public void Normalize()
    {
        Chapter = Math.Max(1, Chapter);
        Stage = Math.Max(1, Stage);

        if (StageSave == null)
        {
            StageSave = new StageSaveData();
        }

        if (SkillLevels == null)
        {
            SkillLevels = CreateDefaultSkillLevels();
        }

        if (Rebirth == null)
        {
            Rebirth = new RebirthSaveData();
        }

        if (Equipment == null)
        {
            Equipment = new EquipmentSaveData();
        }
    }

    public static List<SkillSaveData> CreateDefaultSkillLevels()
    {
        return new List<SkillSaveData> { new SkillSaveData { Id = SkillIds.SwordAttack, Level = 1 } };
    }
}
