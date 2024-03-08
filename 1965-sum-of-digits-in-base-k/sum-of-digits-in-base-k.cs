public class Solution
{
    public int SumBase(int n, int k)
    {
        var s = 0;

        while (n > 0)
        {
            s += n % k;
            n  = n / k;
        }

        return s;
    }
}