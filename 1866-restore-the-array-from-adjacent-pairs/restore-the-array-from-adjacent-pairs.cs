public class Solution
{
    public int[] RestoreArray(int[][] adjacentPairs)
    {
        var n = adjacentPairs.Length + 1;
        var dict = new Dictionary<int, List<int>>(n);
        var unique = new HashSet<int>();

        foreach (var pair in adjacentPairs)
        {
            if (!unique.Add(pair[0]))
                unique.Remove(pair[0]);

            if (!unique.Add(pair[1]))
                unique.Remove(pair[1]);

            if (!dict.TryGetValue(pair[0], out var adjacent0))
                dict[pair[0]] = adjacent0 = new();

            if (!dict.TryGetValue(pair[1], out var adjacent1))
                dict[pair[1]] = adjacent1 = new();

            adjacent0.Add(pair[1]);
            adjacent1.Add(pair[0]);
        }

        var first = unique.First();
        var result = new List<int>(n);
        result.Add(first);
        result.Add(dict[first][0]);

        while (result.Count < n)
        {
            var adjacent = dict[result[^1]];
            var next = adjacent.First(a => a != result[^2]);
            result.Add(next);
        }

        return result.ToArray();
    }
}