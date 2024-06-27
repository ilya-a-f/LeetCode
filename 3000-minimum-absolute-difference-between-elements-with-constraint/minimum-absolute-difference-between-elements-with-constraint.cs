public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var values = new SortedSet<int?>();

        for (var i = x; i < nums.Count; i++)
        {
            values.Add(nums[i - x]);

            if (values.Contains(nums[i]))
                return 0;

            var lower = values.GetViewBetween(int.MinValue, nums[i] - 1).Max;
            var upper = values.GetViewBetween(nums[i] + 1, int.MaxValue).Min;

            if (lower is not null)
                result = Math.Min(result, nums[i] - lower.Value);
            
            if (upper is not null)
                result = Math.Min(result, upper.Value - nums[i]);
        }

        return result;
    }
}