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

            var index = values.BinarySearch(nums[i]);
            index = index < 0 ? ~index : index;

            if (index > 0)
            {
                var diff = Math.Abs(nums[i] - values[index - 1]);
                result = Math.Min(result, diff);
            }

            if (index < values.Count)
            {
                var diff = Math.Abs(nums[i] - values[index]);
                result = Math.Min(result, diff);
            }
        }

        return result;
    }
}