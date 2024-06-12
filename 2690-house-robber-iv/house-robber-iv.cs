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
            var robbed = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                if (nums[i] <= capability)
                {
                    robbed++;
                    i++;
                }
            }

            return robbed >= k;
        }
    }
}