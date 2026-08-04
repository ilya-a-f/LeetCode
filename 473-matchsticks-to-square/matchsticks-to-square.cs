public class Solution
{
    public bool Makesquare(int[] matchsticks)
    {
        var n = matchsticks.Length;
        var perimeter = matchsticks.Sum();
        var (sideLength, rem) = int.DivRem(perimeter, 4);
        if (rem != 0)
            return false;

        Array.Sort(matchsticks, (a, b) => b - a);
        var cache = new Dictionary<int, bool>();
        return TryMakeSquare(length: 0, used: 0);

        bool TryMakeSquare(int length, int used)
        {
            if (length == sideLength)
                length = 0;

            if (int.PopCount(used) == n)
                return length == 0;
            
            var key = used;
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i < n; i++)
            {
                if ((used & 1 << i) != 0)
                    continue;

                if (length + matchsticks[i] > sideLength)
                    continue;

                if (TryMakeSquare(length + matchsticks[i], used | 1 << i))
                    return true;
            }

            return cache[key] = false;
        }
    }
}