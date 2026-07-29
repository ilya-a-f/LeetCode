public class Solution
{
    public int NumberOfPatterns(int m, int n)
    {
        //if (m > n)
          //  return 0;

        var result = 0;
        Generate(endpoints: 0, prev: 0);
        return result;

        void Generate(int endpoints, int prev)
        {
            if (int.PopCount(endpoints) >= m)
                result += 1;

            if (int.PopCount(endpoints) == n)
                return;

            for (var i = 1; i <= 9; i++)
            {
                if ((endpoints & 1 << i) != 0)
                    continue;

                if (!IsValid(i, prev, endpoints))
                    continue;

                Generate(endpoints | 1 << i, i);
            }
        }

        bool IsValid(int curr, int prev, int endpoints)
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