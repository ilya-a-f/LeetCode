public class Solution
{
    public int MaximumCostSubstring(string s, string chars, int[] vals)
    {
        var current = 0;
        var result = int.MinValue;
        var costs = chars.Zip(vals).ToDictionary();

        foreach (var c in s)
        {
            var cost = costs.GetValueOrDefault(c, c - 'a' + 1);
            current = Math.Max(current + cost, 0);
            result = Math.Max(current, result);
        }

        return result;
    }
}