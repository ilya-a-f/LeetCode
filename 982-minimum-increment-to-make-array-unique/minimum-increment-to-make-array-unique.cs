public class Solution
{
    public int MinIncrementForUnique(int[] nums)
    {
        Array.Sort(nums);

        var result = 0;
        var prev = nums[0];

        foreach (var num in nums.Skip(1))
        {
            var delta = Math.Max(prev - num + 1, 0);
            result += delta;
            prev = num + delta;
        }

        return result;
    }
}