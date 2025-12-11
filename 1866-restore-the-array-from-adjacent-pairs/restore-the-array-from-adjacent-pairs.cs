public class Solution
{
    public int[] RestoreArray(int[][] adjacentPairs)
    {
        var n = adjacentPairs.Length + 1;
        var dict = new Dictionary<int, List<int>>(n);

        foreach (var pair in adjacentPairs)
        {
            if (!dict.TryGetValue(pair[0], out var adjacent0))
                dict[pair[0]] = adjacent0 = new();

            if (!dict.TryGetValue(pair[1], out var adjacent1))
                dict[pair[1]] = adjacent1 = new();

            adjacent0.Add(pair[1]);
            adjacent1.Add(pair[0]);
        }

        var first = dict.First(kv => kv.Value.Count == 1);
        var result = new List<int>(n);
        result.Add(first.Key);
        result.Add(first.Value[0]);

        while (result.Count < n)
        {
            var adjacent = dict[result[^1]];
            var next = adjacent.First(a => a != result[^2]);
            result.Add(next);
        }

        return result.ToArray();
    }
}