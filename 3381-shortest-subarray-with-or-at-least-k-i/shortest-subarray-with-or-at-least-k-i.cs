public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var length = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            var or = 0;

            for (var j = i; j < nums.Length; j++)
            {
                if (j - i + 1 >= length)
                    break;

                or |= nums[j];

                if (or >= k)
                {
                    length = Math.Min(length, j - i + 1);
                    break;
                }
            }
        }

        return length == int.MaxValue ? -1 : length;
    }
}