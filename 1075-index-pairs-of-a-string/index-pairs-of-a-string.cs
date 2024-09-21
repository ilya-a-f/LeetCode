public class Solution
{
    public int[][] IndexPairs(string text, string[] words)
    {
        var set = words.ToHashSet();
        var comparer = Comparer<int[]>.Create((a, b) =>
            a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);
        var result = new SortedSet<int[]>(comparer);

        for (var i = 0; i < text.Length; i++)
        for (var j = i; j < text.Length; j++)
        {
            var length = j - i + 1;
            var subtext = text.Substring(i, j - i + 1);

            if (set.Contains(subtext))
                result.Add([i, j]);
        }

        return result.ToArray(); 
    }
}