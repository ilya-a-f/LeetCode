using IndexValue = (int index, int value);

public class Solution
{
    public int MaxWidthRamp(int[] nums)
    {
        var result = 0;
        var values = new List<IndexValue>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (values.Count == 0 || nums[i] < values[^1].value)
            {
                values.Add((i, nums[i]));
            }
            else
            {
                var start = FindStartOfRamp(nums[i]);
                result = Math.Max(result, i - start);
            }
        }

        return result;

        int FindStartOfRamp(int num)
        {
            var left = 0;
            var right = values.Count;

            while (left < right)
            {
                var mid = left + (right - left) / 2;
                var val = values[mid].value;
                if (val <= num)
                    right = mid;
                else
                    left = mid + 1;
            }

            return values[left].index;
        }
    }
}