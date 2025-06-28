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
            var sum = SumOfDigits(i);
            var size = ++sizes[sum];

            if (size > maxSize)
            {
                maxSize = size;
                result = 0;
            }

            if (size == maxSize)
                result += 1;
        }

        return result;

        int SumOfDigits(int d)
        {
            var sum = 0;

            while (d > 0)
            {
                (d, var rem) = int.DivRem(d, 10);
                sum += rem;
            }

            return sum;
        }
    }
}