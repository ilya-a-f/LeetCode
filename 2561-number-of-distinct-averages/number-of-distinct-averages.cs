public class Solution
{
    public int DistinctAverages(int[] nums) => nums
        .OrderDescending()
        .Zip(nums.Order(), (a, b) => a + b)
        .Distinct()
        .Count();
}