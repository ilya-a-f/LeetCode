public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k) => nums
        .Select((num, index) => (num, index))
        .OrderByDescending(el => el.num)
        .Take(k)
        .OrderBy(el => el.index)
        .Select(el => el.num)
        .ToArray();
}