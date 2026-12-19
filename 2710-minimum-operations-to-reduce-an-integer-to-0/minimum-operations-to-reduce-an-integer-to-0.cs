public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;

        while (n > 0)
        {
            var (div, rem) = int.DivRem(n, 2);

            if (rem == 1 && div % 2 == 1)
            {
                n += 1;
                result += 1;
            }
            else if (rem == 1)
                result += 1;

            n /= 2;
        }

        return result;
    }
}