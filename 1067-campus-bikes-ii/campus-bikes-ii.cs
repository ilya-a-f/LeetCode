public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        int n = workers.Length;
        int m = bikes.Length;
        // Replaced Dictionary<(int,int), int> with a 2D array for O(1) direct indexing (no hashing overhead)
        var cache = new int[n + 1, 1 << m];
        for (var w = 0; w <= n; w++)
            for (var u = 0; u < (1 << m); u++)
                cache[w, u] = -1; // -1 sentinel marks an uncomputed state

        return Search(worker: 0, used: 0);

        int Search(int worker, int used)
        {
            if (worker == n)
                return 0;

            if (cache[worker, used] != -1) // direct array lookup instead of dictionary TryGetValue
                return cache[worker, used];

            var result = int.MaxValue;

            for (var bike = 0; bike < m; bike++)
            {
                if ((used & 1 << bike) != 0)
                    continue;

                var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                var next = Search(worker + 1, used | 1 << bike);
                result = Math.Min(result, distX + distY + next);
            }

            return cache[worker, used] = result; // store result directly in array
        }
    }
}