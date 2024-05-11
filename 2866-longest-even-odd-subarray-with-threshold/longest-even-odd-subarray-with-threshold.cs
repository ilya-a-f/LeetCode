public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;

        for (var start = 0; start < nums.Length; start++)
        {
            if (int.IsOddInteger(nums[start]))
                continue;

            for (var end = start; end < nums.Length; end++)
            {
                if (nums[end] > threshold)
                {
                    start = end;
                    break;
                }

                if (end - 1 >= start && int.IsEvenInteger(nums[end - 1] + nums[end]))
                {
                    start = end - 1;
                    break;
                }

                result = Math.Max(result, end - start + 1);

                if (end == nums.Length - 1)
                {
                    return result;
                }
            }
        }

        return result;
    }
}