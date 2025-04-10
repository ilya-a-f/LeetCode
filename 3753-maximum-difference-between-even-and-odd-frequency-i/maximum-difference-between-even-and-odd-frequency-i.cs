public class Solution
{
    public int MaxDifference(string s)
    {
        var dict = new Dictionary<char, int>();
        foreach (var c in s)
            if (!dict.TryAdd(c, 1))
                dict[c] += 1;

        var max = int.MinValue;
        var min = int.MaxValue;

        foreach (var freq in dict.Values)
        {
            if (int.IsOddInteger(freq))
                max = Math.Max(max, freq);
            else
                min = Math.Min(min, freq);
        }

        return max - min;
    }
}