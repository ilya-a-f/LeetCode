public class Solution
{
    public int CountNicePairs(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var result = 0;

        foreach (var num in nums)
        {
            var diff = num - Rev(num);
            dict.TryAdd(diff, 0);
            result += dict[diff];
            result %= 1_000_000_007;
            dict[diff] += 1;
        }

        return result;

        int Rev(int num)
        {
            var res = 0;

            for (; num > 0; num /= 10)
                res = res * 10 + num % 10;

            return res;
        }
    }
}