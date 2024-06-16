public class Solution
{
    public int MinCapability(int[] nums, int k)
    {
        var left = int.MaxValue;
        var right = int.MinValue;

        foreach (var num in nums)
        {
            left = Math.Min(num, left);
            right = Math.Max(num, right);
        }

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckCapability(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckCapability(int capability)
        {
            var robbed = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                if (nums[i] <= capability)
                {
                    i += 1;

                    if ((robbed += 1) >= k)
                        return true;
                }
            }

            return false;
        }
    }
}