public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k) => nums
        .Select((num, i) => (num, i))
        .OrderByDescending(a => a.num)
        .Take(k)
        .OrderBy(a => a.i)
        .Select(a => a.num)
        .ToArray();
}