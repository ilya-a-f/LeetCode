public class Solution
{
    public int FindMinimumTime(IList<int> strength, int k)
    {
        var n = strength.Count;
        var cache = new Dictionary<int, int>();
        var needBreak = (1 << n) - 1;
        TryBreak(needBreak);
        Console.WriteLine(needBreak);

        return cache[needBreak];

        int TryBreak(int needBreak)
        {
            if (!cache.TryGetValue(needBreak, out var result))
                result = int.MaxValue;
            else
                return result;
        
            if (int.PopCount(needBreak) == 0)
                return 0;

            for (var i = 0; i < n; i++)
            {
                if ((needBreak & (1 << i)) == 0)
                    continue;

                var x = 1 + (n - int.PopCount(needBreak)) * k;
                var currTime = (strength[i] + x - 1) / x;
                var nextTime = TryBreak(needBreak ^ (1 << i));
                result = Math.Min(result, currTime + nextTime);
            }

            return cache[needBreak] = result;
        }
    }
}