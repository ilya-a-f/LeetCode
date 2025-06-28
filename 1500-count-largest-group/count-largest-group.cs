public class Solution
{
    public int CountLargestGroup(int n)
    {
        var digits = (int)Math.Log10(n) + 1;
        var len = digits * 9 + 1;
        Span<int> freq = stackalloc int[len];
        var result = 0;
        var maxFreq = 0;

        for (var i = 1; i <= n; i++)
        {
            var sum = 0;
            for (var d = i; d > 0; d /= 10)
                sum += d % 10;

            freq[sum] += 1;
            if (freq[sum] > maxFreq)
            {
                maxFreq = freq[sum];
                result = 1;
            }
            else if (freq[sum] == maxFreq)
            {
                result += 1;
            }
        }

        return result;
    }
}