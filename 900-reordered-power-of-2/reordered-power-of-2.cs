public class Solution
{
    public bool ReorderedPowerOf2(int n)
    {
        Span<int> target = stackalloc int[10];
        Span<int> source = stackalloc int[10];
        CountDigits(target, n);

        for (var i = 0; i < sizeof(int) * 8 - 1; i++)
        {
            CountDigits(source, 1 << i);
            if (target.SequenceEqual(source))
                return true;
        }

        return false;

        void CountDigits(Span<int> digits, int n)
        {
            digits.Clear();

            for (; n > 0; n /= 10)
                digits[n % 10] += 1;
        }
    }
}