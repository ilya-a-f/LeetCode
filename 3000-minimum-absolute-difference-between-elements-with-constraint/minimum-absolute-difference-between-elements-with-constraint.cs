public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var values = new List<int>();

        for (var i = x; i < nums.Count; i++)
        {
            var pos = values.BinarySearch(nums[i - x]);
            pos = pos < 0 ? ~pos : pos;
            values.Insert(pos, nums[i - x]);

            var j = Math.Abs(values.BinarySearch(nums[i]) + 1);

            if (j > 0)
            {
                var diff = Math.Abs(nums[i] - values[j - 1]);
                result = Math.Min(result, diff);
            }

            if (j < values.Count)
            {
                var diff = Math.Abs(nums[i] - values[j]);
                result = Math.Min(result, diff);
            }
        }

        return result;
    }
}