public class Solution
{
    public long MinCuttingCost(int n, int m, int k)
    {       
        var log = Math.Max(n, m);
        if (log <= k)
            return 0;
        
        return 1L * (log - k) * k;
    }
}