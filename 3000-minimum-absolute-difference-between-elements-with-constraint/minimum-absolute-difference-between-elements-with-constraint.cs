public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var values = new SortedSet<int>();
        values.UnionWith([int.MinValue, int.MaxValue]);

        for (var i = x; i < nums.Count; i++)
        {
            values.Add(nums[i - x]);

            if (values.Contains(nums[i]))
                return 0;

            long lower = values.GetViewBetween(int.MinValue, nums[i] - 1).Max;
            long upper = values.GetViewBetween(nums[i] + 1, int.MaxValue).Min;
            result = (int)Math.Min(result, nums[i] - lower);
            result = (int)Math.Min(result, upper - nums[i]);
        }

        return result;
    }
}