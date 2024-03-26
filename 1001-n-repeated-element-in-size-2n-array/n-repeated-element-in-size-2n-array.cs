public class Solution
{
    public int RepeatedNTimes(int[] nums) =>
    (
        from k in new[] { 1, 2, 3 }
        from i in Enumerable.Range(0, nums.Length - k)
        where nums[i] == nums[i + k]
        select nums[i]
    ).First();
}