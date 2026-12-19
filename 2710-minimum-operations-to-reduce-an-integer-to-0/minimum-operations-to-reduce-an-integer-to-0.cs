public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;

        for (; n > 0; n >>= 1)
        {
            var div = n >> 1;
            var rem = n & 1;
            n += rem & div;
            result += rem;
        }

        return result;
    }
}