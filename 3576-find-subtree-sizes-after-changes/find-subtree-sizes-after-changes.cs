public class Solution
{
    public int[] FindSubtreeSizes(int[] parent, string s)
    {
        var n = parent.Length;
        var result = new int[n];
        Array.Fill(result, 1);
        var arr = BuildAdjacencyArr();
        var dict = new Dictionary<char, int>();
        Dfs(0, dict, result);
        return result;

        int Dfs(int i, Dictionary<char, int> dict, int[] result)
        {
            var hasPrev = dict.TryGetValue(s[i], out var prev);
            dict[s[i]] = i;

            foreach (var child in arr[i])
            {
                var count = Dfs(child, dict, result);
                result[i] += count;
            }

            if (hasPrev)
            {
                dict[s[i]] = prev;
                result[prev] += result[i];
                return 0;
            }
            else
            {
                dict.Remove(s[i]);
                return result[i];
            }
        }

        List<int>[] BuildAdjacencyArr()
        {
            var arr = new List<int>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            for (var i = 1; i < n; i++)
                arr[parent[i]].Add(i);

            return arr;
        }
    }
}