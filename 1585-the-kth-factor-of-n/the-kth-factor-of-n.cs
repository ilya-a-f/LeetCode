public class Solution
{
    public int KthFactor(int n, int k)
    {
        for (var factor = 1; factor <= n; factor++)
        {
            if (n % factor == 0 && --k == 0)
                return factor;
        }

        return -1;
    }
}