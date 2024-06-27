public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        long result = int.MaxValue;
        var set = new SortedSet<long>();
        set.UnionWith([int.MinValue, int.MaxValue]);

        for (var i = x; i < nums.Count; i++)
        {
            set.Add(nums[i - x]);

            if (set.Contains(nums[i]))
                return 0;

            var lower = set.GetViewBetween(int.MinValue, nums[i] - 1).Max;
            var upper = set.GetViewBetween(nums[i] + 1, int.MaxValue).Min;
            result = Math.Min(result, nums[i] - lower);
            result = Math.Min(result, upper - nums[i]);
        }

        return (int)result;
    }
}