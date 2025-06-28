using System.Buffers;
public class Solution
{
    public int CountLargestGroup(int n)
    {
        var digits = (int)Math.Log10(n) + 1;
        var length = digits * 9 + 1;
        var sizes = ArrayPool<int>.Shared.Rent(length);
        Array.Clear(sizes);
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

        ArrayPool<int>.Shared.Return(sizes);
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