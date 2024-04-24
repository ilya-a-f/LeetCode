public class Solution
{
    public bool IsGood(int[] nums) =>
        Enumerable.Range(1, nums.Length - 1)
            .Append(nums.Length - 1)
            .SequenceEqual(nums.Order());
}