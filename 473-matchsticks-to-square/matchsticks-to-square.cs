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
        var cache = new Dictionary<(int, int, int), bool>();
        return TryMakeSquare(side: 0, length: 0, used: 0);

        bool TryMakeSquare(int side, int length, int used)
        {
            if (length > sideLength)
                return false;

            if (length == sideLength)
            {
                length = 0;
                side += 1;
            }

            if (side == 4)
                return true;
            
            var key = (side, length, used);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i < n; i++)
            {
                if ((used & 1 << i) != 0)
                    continue;

                if (TryMakeSquare(side, length + matchsticks[i], used | 1 << i))
                    return true;
            }

            return cache[key] = false;
        }
    }
}