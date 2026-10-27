public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var result = new SortedSet<int>(arrays[0]);
        Array.ForEach(arrays, a => result.IntersectWith(a));
        return result.ToList();
    }
}