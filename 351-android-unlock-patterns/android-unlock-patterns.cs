public class Solution
{
    public int NumberOfPatterns(int m, int n)
    {
        var cache = new Dictionary<(int, int), int>();
        return Count(endpoints: 0, prev: 0);

        int Count(int endpoints, int prev)
        {
            if (cache.TryGetValue((endpoints, prev), out var count))
                return count;

            if (int.PopCount(endpoints) >= m)
                count += 1;

            if (int.PopCount(endpoints) == n)
                return cache[(endpoints, prev)] = count;

            for (var curr = 1; curr <= 9; curr++)
            {
                if ((endpoints & 1 << curr) != 0)
                    continue;

                if (!IsValid(endpoints, prev, curr))
                    continue;

                count += Count(endpoints | 1 << curr, curr);
            }

            return cache[(endpoints, prev)] = count;
        }

        bool IsValid(int endpoints, int prev, int curr)
        {
            var check = (1 << prev | 1 << curr) switch
            {
                1 << 1 | 1 << 3 => 1 << 2,
                1 << 4 | 1 << 6 => 1 << 5,
                1 << 7 | 1 << 9 => 1 << 8,

                1 << 1 | 1 << 7 => 1 << 4,
                1 << 2 | 1 << 8 => 1 << 5,
                1 << 3 | 1 << 9 => 1 << 6,

                1 << 1 | 1 << 9 => 1 << 5,
                1 << 3 | 1 << 7 => 1 << 5,

                _ => 0,
            };

            return check == 0 || (endpoints & check) != 0;
        }
    }
}