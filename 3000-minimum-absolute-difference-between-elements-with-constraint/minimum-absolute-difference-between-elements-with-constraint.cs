public class Solution
{
    const int max = 1_000_000_000;

    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var set = new SortedSet<int>();
        set.UnionWith([nums.Min() - max, nums.Max() + max]);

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

        return result;
    }
}