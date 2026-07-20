public class Solution
{
    public int FindMinimumTime(IList<int> strength, int k)
    {
        var n = strength.Count;
        var cache = new Dictionary<int, int>();
        return TryBreak(broken: 0);

        int TryBreak(int broken)
        {
            if (!cache.TryGetValue(broken, out var result))
                result = int.MaxValue;
            else
                return result;
        
            if (int.PopCount(broken) == n)
                return 0;

            for (var i = 0; i < n; i++)
            {
                if ((broken & (1 << i)) != 0)
                    continue;

                var x = 1 + int.PopCount(broken) * k;
                var currTime = (strength[i] + x - 1) / x;
                var nextTime = TryBreak(broken | (1 << i));
                result = Math.Min(result, currTime + nextTime);
            }

            return cache[broken] = result;
        }
    }
}