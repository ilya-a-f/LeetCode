public class Solution
{
    public int CountLargestGroup(int n)
    {
        var digits = (int)Math.Log10(n) + 1;
        var length = digits * 9 + 1;
        Span<int> sizes = stackalloc int[length];
        var maxSize = 0;
        var result = 0;

        for (var i = 1; i <= n; i++)
        {
            var sum = 0;
            for (var d = i; d > 0; d /= 10)
                sum += d % 10;

            var size = sizes[sum] += 1;
            if (sizes[sum] > maxSize)
            {
                maxSize = size;
                result = 0;
            }

            if (size == maxSize)
                result += 1;
        }

        return result;
    }
}