public class Solution
{
    public bool FindSubarrays(int[] nums) =>
    (
        from i in Enumerable.Range(0, nums.Length - 1)
        let sum = nums[i] + nums[i + 1]
        group i by sum into g
        where g.Count() >= 2
        select 1
    ).Any();
}