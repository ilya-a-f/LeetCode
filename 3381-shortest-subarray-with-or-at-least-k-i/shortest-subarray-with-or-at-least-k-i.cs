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

                if ((or |= nums[j]) >= k)
                    length = Math.Min(length, j - i + 1);
            }
        }

        return length == int.MaxValue ? -1 : length;
    }
}