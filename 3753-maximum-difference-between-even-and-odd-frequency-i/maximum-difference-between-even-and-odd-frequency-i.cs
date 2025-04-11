public class Solution
{
    public int MaxDifference(string s)
    {
        var freq = new Dictionary<char, int>();
        foreach (var c in s)
            freq[c] = freq.GetValueOrDefault(c) + 1;

        var max = int.MinValue;
        var min = int.MaxValue;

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