public class Solution
{
    public int MinCapability(int[] nums, int k)
    {
        var left = nums.Min();
        var right = nums.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckCapability(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckCapability(int capability)
        {
            var count = 0;
            var robbed = false;

            foreach (var num in nums)
            {
                if (!robbed && num <= capability)
                {
                    robbed = true;

                    if (++count == k)
                        return true;
                }
                else
                    robbed = false;
            }

            return false;
        }
    }
}