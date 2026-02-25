public class Solution
{
    public int[] SortByBits(int[] arr) => arr
        .OrderBy(a => (int.PopCount(a), a))
        .ToArray();
}