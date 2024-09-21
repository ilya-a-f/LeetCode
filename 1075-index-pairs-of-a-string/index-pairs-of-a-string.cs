public class Solution
{
    public int[][] IndexPairs(string text, string[] words)
    {
        var dict = new Dictionary<string, List<int[]>>();

        for (var i = 0; i < text.Length; i++)
        for (var j = i; j < text.Length; j++)
        {
            var length = j - i + 1;
            var subtext = text.Substring(i, j - i + 1);

            if (!dict.TryGetValue(subtext, out var list))
                dict[subtext] = list = new();

            list.Add([i, j]);
        }

        var result = new List<int[]>();
        foreach (var word in words)
        {
            if (dict.TryGetValue(word, out var indexes))
                result.AddRange(indexes);
        }
        
        return result.OrderBy(a => a[0]).ThenBy(a => a[1]).ToArray();        
    }
}