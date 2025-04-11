public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var sum = nums.Sum();
        return nums.Take(nums.Length - 1).Count(num =>
            int.IsEvenInteger((sum -= 2 * num)));
    }
}