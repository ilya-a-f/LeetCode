public class Solution
{
    public int MinimumSplits(int[] nums)
    {
        var result = 1;
        var gcd = nums[0];

        for (var i = 0; i < nums.Length; i++)
        {
            gcd = GCD(gcd, nums[i]);

            if (gcd == 1)
            {
                gcd = nums[i];
                result += 1;
            }
        }

        return result;
    }

    static int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }
}