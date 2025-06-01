public class Solution
{
    public long DistributeCandies(int n, int limit)
    {
        var result = 0L;

        for (var i = 0; i <= Math.Min(n, limit); i++)
        {
            var r = Math.Max(n - i, 0);

            if (r <= limit * 2)
            {
                var min = Math.Max(0, r - limit);
                var max = Math.Min(limit, r);
                result += max - min + 1;
            }
        }

        return result;        
    }
}