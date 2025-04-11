public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var diff = nums.Sum();
        return nums.Take(nums.Length - 1).Count(num =>
            int.IsEvenInteger(diff -= 2 * num));
    }
}