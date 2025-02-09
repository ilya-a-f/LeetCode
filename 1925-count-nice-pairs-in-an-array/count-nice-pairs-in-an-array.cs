public class Solution
{
    public int CountNicePairs(int[] nums)
    {
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var diff = num - Rev(num);
            dict.TryAdd(diff, 0);
            dict[diff] += 1;
        }

        var result = 0L;
        foreach (var (k, v) in dict)
        {
            result += 1L * v * (v - 1) / 2;
            result %= 1_000_000_007;
        }

        return (int)result;

        int Rev(int num)
        {
            var res = 0;

            for (; num > 0; num /= 10)
                res = res * 10 + num % 10;

            return res;
        }
    }
}