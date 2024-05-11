public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;

        for (var start = 0; start < nums.Length; start++)
        {
            if (nums[start] % 2 != 0)
                continue;

            for (var j = start; j < nums.Length; j++)
            {
                if (nums[j] > threshold)
                {
                    start = j;
                    break;
                }

                if (j - 1 >= start && nums[j - 1] % 2 == nums[j] % 2)
                {
                    start = nums[j] % 2 == 0 ? j - 1 : j;
                    break;
                }

                result = Math.Max(result, j - start + 1);
            }
        }

        return result;
    }
}