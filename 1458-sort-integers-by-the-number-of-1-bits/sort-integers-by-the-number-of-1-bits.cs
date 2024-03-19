public class Solution
{
    public int[] SortByBits(int[] arr) => arr
        .OrderBy(a => int.PopCount(a))
        .ThenBy(a => a)
        .ToArray();
}