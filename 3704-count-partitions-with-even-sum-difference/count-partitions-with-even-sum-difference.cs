public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var left = 0;
        var sum = nums.Sum();

        return nums.Take(nums.Length - 1).Count(num =>
            int.IsEvenInteger((left += num) - (sum -= num)));
    }
}