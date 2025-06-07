public class Solution
{
    public long MinCuttingCost(int n, int m, int k)
    {       
        var log = Math.Max(n, m);
        if (log <= k)
            return 0;
        
        var result = long.MaxValue;
        for (var i = 1L; i < log; i++)
            if (i <= k && (log - i) <= k)
                result = Math.Min(result, i * (log - i));
        
        return result;
    }
}