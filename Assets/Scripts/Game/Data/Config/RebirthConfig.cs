using System.Collections.Generic;
using System.Runtime.Serialization;

public class RebirthConfig : IValidatable
{
    public double PointGoldUnit { get; set; } = 1000;
    public double PointExponent { get; set; } = 0.5;
    public int MinChapter { get; set; } = 1;
    public int MinStage { get; set; } = 2;

    public List<RebirthAbilityData> Abilities { get; set; } = new List<RebirthAbilityData>();

    private readonly Dictionary<string, RebirthAbilityData> _abilityById = new Dictionary<string, RebirthAbilityData>();

    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        Abilities ??= new List<RebirthAbilityData>();
        BuildAbilityLookup();
    }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (PointGoldUnit <= 0)
        {
            errors.Add($"PointGoldUnit은 0보다 커야 합니다. ({PointGoldUnit})");
        }

        if (PointExponent <= 0)
        {
            errors.Add($"PointExponent는 0보다 커야 합니다. ({PointExponent})");
        }

        if (MinChapter < 1)
        {
            errors.Add($"MinChapter는 1 이상이어야 합니다. ({MinChapter})");
        }

        if (MinStage < 1)
        {
            errors.Add($"MinStage는 1 이상이어야 합니다. ({MinStage})");
        }

        HashSet<string> ids = new HashSet<string>();

        for (int i = 0; i < Abilities.Count; i++)
        {
            RebirthAbilityData ability = Abilities[i];

            if (ability == null)
            {
                errors.Add($"Abilities[{i}]가 비어 있습니다.");
                continue;
            }

            foreach (string error in ability.Validate())
            {
                errors.Add($"Abilities[{i}].{error}");
            }

            if (!string.IsNullOrWhiteSpace(ability.Id) && !ids.Add(ability.Id))
            {
                errors.Add($"Abilities[{i}]: Id가 중복됩니다. ({ability.Id})");
            }
        }

        return errors;
    }

    public RebirthAbilityData GetAbility(string id)
    {
        if (string.IsNullOrEmpty(id)) { return null; }

        _abilityById.TryGetValue(id, out RebirthAbilityData ability);
        return ability;
    }

    private void BuildAbilityLookup()
    {
        _abilityById.Clear();

        for (int i = 0; i < Abilities.Count; i++)
        {
            RebirthAbilityData ability = Abilities[i];

            if (ability == null || string.IsNullOrEmpty(ability.Id) || _abilityById.ContainsKey(ability.Id)) { continue; }

            _abilityById.Add(ability.Id, ability);
        }
    }
}
