public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        int n = nums.Length;
        long prefixSum = 0, suffixSum = 0;
        int r = 0;
        int best = int.MaxValue;

        // Build the largest possible suffix window for l = 0
        while (r < n && suffixSum + nums[n - r - 1] <= x)
        {
            suffixSum += nums[n - r - 1];
            r++;
        }
        if (prefixSum + suffixSum == x)
            best = r;

        for (int l = 1; l <= n; l++)
        {
            prefixSum += nums[l - 1];

            // Shrink suffix window if it overlaps the prefix or sum exceeds x
            while (r > 0 && (l + r > n || prefixSum + suffixSum > x))
            {
                suffixSum -= nums[n - r];
                r--;
            }

            if (prefixSum + suffixSum == x)
                best = Math.Min(best, l + r);
        }

        return best == int.MaxValue ? -1 : best;
    }
}