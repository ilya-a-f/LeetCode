public class Solution
{
    public bool ReorderedPowerOf2(int n)
    {
        Span<int> target = stackalloc int[10];
        CountDigits(target, n);

        for (var i = 1; i > 0; i <<= 1)
        {
            Span<int> source = stackalloc int[10];
            CountDigits(source, i);

            if (target.SequenceEqual(source))
                return true;
        }

        return false;

        void CountDigits(Span<int> digits, int n)
        {
            for (; n > 0; n /= 10)
                digits[n % 10] += 1;
        }
    }
}