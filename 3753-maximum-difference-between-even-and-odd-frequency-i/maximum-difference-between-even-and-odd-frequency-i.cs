public class Solution
{
    public int MaxDifference(string s)
    {
        var max = int.MinValue;
        var min = int.MaxValue;

        var freq = s.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());


        foreach (var f in freq.Values)
        {
            if (int.IsOddInteger(f))
                max = Math.Max(max, f);
            else
                min = Math.Min(min, f);
        }

        return max - min;
    }
}