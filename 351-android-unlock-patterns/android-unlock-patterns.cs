public class Solution
{
    public int NumberOfPatterns(int m, int n)
    {
        return Count(endpoints: 0, prev: 0);

        int Count(int endpoints, int prev)
        {
            var count = 0;

            if (int.PopCount(endpoints) >= m)
                count += 1;

            if (int.PopCount(endpoints) == n)
                return count;

            for (var i = 1; i <= 9; i++)
            {
                if ((endpoints & 1 << i) != 0)
                    continue;

                if (!IsValid(endpoints, prev, i))
                    continue;

                count += Count(endpoints | 1 << i, i);
            }

            return count;
        }

        bool IsValid(int endpoints, int prev, int curr)
        {
            var check = (1 << curr | 1 << prev) switch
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