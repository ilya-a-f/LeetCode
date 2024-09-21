public class Solution
{
    public int[][] IndexPairs(string text, string[] words)
    {
        var set = words.ToHashSet();
        var result = new List<int[]>();

        for (var i = 0; i < text.Length; i++)
        for (var j = i; j < text.Length; j++)
        {
            var length = j - i + 1;
            var subtext = text.Substring(i, j - i + 1);

            if (set.Contains(subtext))
                result.Add([i, j]);
        }

        return result.OrderBy(a => a[0]).ThenBy(a => a[1]).ToArray();        
    }
}