using System;
using System.Collections.Generic;

[Serializable]
public class RebirthSaveData
{
    public int RebirthCount;
    public double Points;
    public int UnlockedCount;
    public Dictionary<string, int> AbilityLevels = new Dictionary<string, int>();
}
