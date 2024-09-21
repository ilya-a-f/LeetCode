public class Solution
{
    static IComparer<int[]> comparer =
        Comparer<int[]>.Create((a, b) =>
            a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);

    public int[][] IndexPairs(string text, string[] words)
    {
        var wordset = words.ToHashSet();
        var indexes = new SortedSet<int[]>(comparer);

        for (var i = 0; i <= text.Length - 1; i++)
        for (var j = i + 1; j <= text.Length; j++)
        {
            if (wordset.Contains(text[i..j]))
                indexes.Add([i, j - 1]);
        }

        return indexes.ToArray(); 
    }
}