public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var values = new List<int>();

        for (var i = x; i < nums.Count && result != 0; i++)
        {
            var pos = values.BinarySearch(nums[i - x]);
            if (pos < 0)
                values.Insert(~pos, nums[i - x]);

            var index = values.BinarySearch(nums[i]);
            var j = index < 0 ? ~index : index;

            if (j < values.Count)
            {
                var diff = Math.Abs(nums[i] - values[j]);
                result = Math.Min(result, diff);
            }

            if (j > 0)
            {
                var diff = Math.Abs(nums[i] - values[j - 1]);
                result = Math.Min(result, diff);
            }
        }

        return result;
    }
}