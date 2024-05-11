public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;
        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] % 2 != 0)
                continue;

            for (var j = i; j < nums.Length; j++)
            {
                if (nums[j] > threshold)
                {
                    i = j;
                    break;
                }                

                if (j - 1 >= i && nums[j - 1] % 2 == nums[j] % 2)
                {
                    i = j - 1;
                    break;
                }

                result = Math.Max(result, j - i + 1);
            }
        }

        return result;
    }
}