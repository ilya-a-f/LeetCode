public class Solution
{
    public int[] SortByBits(int[] arr) =>
        arr.OrderBy(int.PopCount).ThenBy(a => a).ToArray();
}