public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;

        for (var start = 0; start < nums.Length; start++)
        {
            if (nums[start] % 2 != 0)
                continue;

            for (var end = start; end < nums.Length; end++)
            {
                if (nums[end] > threshold)
                {
                    start = end;
                    break;
                }

                if (end - 1 >= start && nums[end - 1] % 2 == nums[end] % 2)
                {
                    start = nums[end] % 2 == 0 ? end - 1 : end;
                    break;
                }

                result = Math.Max(result, end - start + 1);
            }
        }

        return result;
    }
}