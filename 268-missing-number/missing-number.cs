public class Solution
{
    public int MissingNumber(int[] nums) =>
        Enumerable.Range(1, nums.Length)
            .Concat(nums)
            .Aggregate((acc, n) => acc ^ n);
}