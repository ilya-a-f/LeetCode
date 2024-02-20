public class Solution
{
    public int MissingNumber(int[] nums)
    {
        return Enumerable.Range(1, nums.Length)
            .Concat(nums)
            .Aggregate((acc, n) => acc ^ n);
    }
}