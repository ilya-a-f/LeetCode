public class Solution
{
    public long GcdSum(int[] nums)
    {
        var result = 0L;
        var n = nums.Length;
        var mx = int.MinValue;
        var prefixGcd = new int[n];

        for (var i = 0; i < n; i++)
        {
            mx = Math.Max(nums[i], mx);
            prefixGcd[i] = Gcd(nums[i], mx);
        }

        Array.Sort(prefixGcd);

        for (var i = 0; i < n / 2; i++)
        {
            var j = n - i - 1;
            result += Gcd(prefixGcd[i], prefixGcd[j]);
        }

        return result;
    }

    static int Gcd(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }
}