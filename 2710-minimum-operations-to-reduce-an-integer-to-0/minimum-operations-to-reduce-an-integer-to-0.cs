public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;

        for (; n > 0; n /= 2)
        {
            var (div, rem) = int.DivRem(n, 2);
            result += rem;
            n += rem & div;
        }

        return result;
    }
}