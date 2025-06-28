public class Solution
{
    public int CountLargestGroup(int n)
    {
        var length = (int)Math.Log10(n) * 9 + 10;
        Span<int> sizes = stackalloc int[length];
        var maxSize = 0;
        var groups = 0;

        for (var i = 1; i <= n; i++)
        {
            var sum = SumOfDigits(i);
            var size = ++sizes[sum];

            if (maxSize < size)
            {
                maxSize = size;
                groups = 0;
            }

            if (maxSize == size)
                groups += 1;
        }

        return groups;

        int SumOfDigits(int d)
        {
            var sum = 0;

            for (; d > 0; d /= 10)
                sum += d % 10;

            return sum;
        }
    }
}