public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var result = new HashSet<int>(arrays[0]);
        Array.ForEach(arrays, result.IntersectWith);
        return Enumerable
            .Range(arrays[0][0], arrays[0][^1])
            .Intersect(result)
            .ToList();
    }
}