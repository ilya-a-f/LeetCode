public class Solution
{
    // Precomputed table: Skip[a,b] = dot that must be visited before directly connecting a and b (0 = none)
    private static readonly int[,] Skip = BuildSkipTable();

    public int NumberOfPatterns(int m, int n)
    {
        // endpoints uses bits 1..9 (not 0..8), so max value is 1022 -> array must be sized 1024, not 512
        var cache = new int[1024, 10];
        // FIX: removed the malformed/duplicate placeholder loop that caused a compile error; kept only the valid initialization loop
        for (var i = 0; i < cache.GetLength(0); i++)
            for (var j = 0; j < 10; j++)
                cache[i, j] = -1; // -1 marks "not computed" since a real count can legitimately be 0

        var corner = Count(endpoints: 1 << 1, prev: 1);
        var middle = Count(endpoints: 1 << 2, prev: 2);
        var center = Count(endpoints: 1 << 5, prev: 5);
        return corner * 4 + middle * 4 + center;

        int Count(int endpoints, int prev)
        {
            if (cache[endpoints, prev] != -1)
                return cache[endpoints, prev];

            var count = 0;
            if (int.PopCount(endpoints) >= m)
                count += 1;

            if (int.PopCount(endpoints) == n)
                return cache[endpoints, prev] = count;

            for (var curr = 1; curr <= 9; curr++)
            {
                if ((endpoints & 1 << curr) != 0)
                    continue;

                if (!IsValid(endpoints, prev, curr))
                    continue;

                count += Count(endpoints | 1 << curr, curr);
            }

            return cache[endpoints, prev] = count;
        }

        bool IsValid(int endpoints, int prev, int curr)
        {
            // O(1) direct array lookup instead of tuple pattern-matching switch (avoids tuple compare overhead)
            var check = Skip[prev, curr];
            return check == 0 || (endpoints & 1 << check) != 0;
        }
    }

    // Build the skip table once, statically, instead of re-evaluating a switch expression on every IsValid call
    private static int[,] BuildSkipTable()
    {
        var skip = new int[10, 10];
        void Set(int a, int b, int mid)
        {
            skip[a, b] = mid;
            skip[b, a] = mid;
        }
        Set(1, 3, 2);
        Set(4, 6, 5);
        Set(7, 9, 8);
        Set(1, 7, 4);
        Set(2, 8, 5);
        Set(3, 9, 6);
        Set(1, 9, 5);
        Set(3, 7, 5);
        return skip;
    }
}