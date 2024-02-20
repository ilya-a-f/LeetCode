public class Solution
{
    public int MissingNumber(int[] nums)
    {
        return nums
            .Concat(Enumerable.Range(0, nums.Length + 1))
            .Aggregate((acc, i) => acc ^ i);
    }
}