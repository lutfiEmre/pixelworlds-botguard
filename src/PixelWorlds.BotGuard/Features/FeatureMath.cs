namespace PixelWorlds.BotGuard.Features;

internal static class FeatureMath
{
    public static double Mean(IReadOnlyList<double> values)
        => values.Count == 0 ? 0 : values.Sum() / values.Count;

    public static double StdDev(IReadOnlyList<double> values)
    {
        if (values.Count < 2) return 0;
        var mean = Mean(values);
        var variance = values.Sum(v => Math.Pow(v - mean, 2)) / (values.Count - 1);
        return Math.Sqrt(variance);
    }

    public static double CoefficientOfVariation(IReadOnlyList<double> values)
    {
        var mean = Mean(values);
        if (mean <= 0) return 0;
        return StdDev(values) / mean;
    }

    public static double NormalizedEntropy<T>(IEnumerable<T> values) where T : notnull
    {
        var counts = values.GroupBy(v => v).Select(g => g.Count()).ToArray();
        if (counts.Length <= 1) return 0;

        var total = counts.Sum();
        var entropy = 0.0;
        foreach (var count in counts)
        {
            var p = (double)count / total;
            entropy -= p * Math.Log(p, 2);
        }

        var max = Math.Log(counts.Length, 2);
        return max <= 0 ? 0 : Math.Clamp(entropy / max, 0, 1);
    }
}
