public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        long result = int.MaxValue;
        var values = new SortedSet<long>([int.MinValue, int.MaxValue]);

        for (var i = x; i < nums.Count; i++)
        {
            values.Add(nums[i - x]);

            if (values.Contains(nums[i]))
                return 0;

            var lower = values.GetViewBetween(int.MinValue, nums[i] - 1).Max;
            var upper = values.GetViewBetween(nums[i] + 1, int.MaxValue).Min;
            result = Math.Min(result, 1L *nums[i] - lower);
            result = Math.Min(result, 1L * upper - nums[i]);
        }

        return (int)result;
    }
}