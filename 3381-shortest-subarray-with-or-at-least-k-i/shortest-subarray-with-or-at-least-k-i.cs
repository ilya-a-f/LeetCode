public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var minLength = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            var or = 0;

            for (var j = i; j < nums.Length; j++)
            {
                var length = j - i + 1;

                if (length >= minLength)
                    break;

                if ((or |= nums[j]) >= k)
                {
                    minLength = Math.Min(length, minLength);
                    break;
                }
            }
        }

        return minLength == int.MaxValue ? -1 : minLength;
    }
}