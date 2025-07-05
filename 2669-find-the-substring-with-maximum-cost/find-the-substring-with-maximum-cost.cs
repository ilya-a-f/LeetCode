public class Solution
{
    public int MaximumCostSubstring(string s, string chars, int[] vals)
    {
        var current = 0;
        var result = int.MinValue;
        var costs = GetCosts();

        foreach (var c in s)
        {
            var cost = costs[c];
            current = Math.Max(current + cost, 0);
            result = Math.Max(current, result);
        }

        return result;

        Dictionary<char, int> GetCosts()
        {
            var costs = new Dictionary<char, int>();

            for (var i = 'a'; i <= 'z'; i++)
                costs[i] = i - 'a' + 1;

            for (var i = 0; i < chars.Length; i++)
                costs[chars[i]] = vals[i];

            return costs;
        }
    }
}