public class Solution
{
    public int LargestUniqueNumber(int[] nums) => nums
        .GroupBy(num => num)
        .Where(gr => gr.Count() == 1)
        .Select(gr => gr.Key)
        .DefaultIfEmpty(-1)
        .Max();
}