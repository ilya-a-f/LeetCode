public class Solution
{
    public int MaximumCostSubstring(string s, string chars, int[] vals)
    {
        var current = 0;
        var result = int.MinValue;
        var costs = new int['z' - 'a' + 1];

        for (var i = 'a'; i <= 'z'; i++)
            costs[i - 'a'] = i - 'a' + 1;

        for (var i = 0; i < chars.Length; i++)
            costs[chars[i] - 'a'] = vals[i];

        foreach (var c in s)
        {
            var cost = costs[c - 'a'];
            current = Math.Max(current + cost, 0);
            result = Math.Max(current, result);
        }

        return result;
    }
}