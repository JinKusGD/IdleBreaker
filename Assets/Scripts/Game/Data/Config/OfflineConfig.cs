using System.Collections.Generic;

public class OfflineConfig : IValidatable
{
    public double MaxSeconds { get; set; } = 43200;
    public double MinSeconds { get; set; } = 60;
    public double ReferenceClearSeconds { get; set; } = 600;
    public double Efficiency { get; set; } = 0.5;

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (MaxSeconds < 0)
        {
            errors.Add($"MaxSeconds는 0 이상이어야 합니다. ({MaxSeconds})");
        }

        if (MinSeconds < 0)
        {
            errors.Add($"MinSeconds는 0 이상이어야 합니다. ({MinSeconds})");
        }

        if (ReferenceClearSeconds <= 0)
        {
            errors.Add($"ReferenceClearSeconds는 0보다 커야 합니다. ({ReferenceClearSeconds})");
        }

        if (Efficiency < 0)
        {
            errors.Add($"Efficiency는 0 이상이어야 합니다. ({Efficiency})");
        }

        return errors;
    }
}
