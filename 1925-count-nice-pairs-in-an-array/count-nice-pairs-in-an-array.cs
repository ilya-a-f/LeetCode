public class Solution
{
    public int CountNicePairs(int[] nums)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var diff = num - Rev(num);
            dict.TryAdd(diff, 0);
            result += dict[diff]++;
            result %= 1_000_000_007;
        }

        return result;
    }

    public int Rev(int num)
    {
        var res = 0;

        for (; num > 0; num /= 10)
            res = res * 10 + num % 10;

        return res;
    }
}