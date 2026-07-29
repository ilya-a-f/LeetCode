public class Solution
{
    public int NumberOfPatterns(int m, int n)
    {
        var cached = new Dictionary<(int, int), int>();
        var corner = Count(endpoints: 1 << 1, prev: 1);
        var middle = Count(endpoints: 1 << 2, prev: 2);
        var center = Count(endpoints: 1 << 5, prev: 5);
        return corner * 4 + middle * 4 + center;

        int Count(int endpoints, int prev)
        {
            var key = (endpoints, prev);

            if (cached.TryGetValue(key, out var count))
                return count;

            if (int.PopCount(endpoints) >= m)
                count += 1;

            if (int.PopCount(endpoints) == n)
                return cached[key] = count;

            for (var curr = 1; curr <= 9; curr++)
            {
                if ((endpoints & 1 << curr) != 0)
                    continue;

                if (!IsValid(endpoints, prev, curr))
                    continue;

                count += Count(endpoints | 1 << curr, curr);
            }

            return cached[key] = count;
        }

        static bool IsValid(int endpoints, int prev, int curr)
        {
            var check = (prev, curr) switch
            {
                (1, 3) or (3, 1) => 2,
                (4, 6) or (6, 4) => 5,
                (7, 9) or (9, 7) => 8,

                (1, 7) or (7, 1) => 4,
                (2, 8) or (8, 2) => 5,
                (3, 9) or (9, 3) => 6,

                (1, 9) or (9, 1) => 5,
                (3, 7) or (7, 3) => 5,

                _ => 0,
            };

            return check == 0 || (endpoints & 1 << check) != 0;
        }
    }
}