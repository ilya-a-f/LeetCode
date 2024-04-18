public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k) => nums
        .Select((num, i) => new { num, i })
        .OrderByDescending(el => el.num)
        .Take(k)
        .OrderBy(el => el.i)
        .Select(el => el.num)
        .ToArray();
}