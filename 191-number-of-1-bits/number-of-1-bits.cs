public class Solution
{
    public int HammingWeight(uint n)
    {
        var w = 0;

        while (n > 0)
        {
            w += (int)n & 1;
            n >>= 1;
        }

        return w;
    }
}