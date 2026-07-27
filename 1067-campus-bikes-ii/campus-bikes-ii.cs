public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        var cache = new Dictionary<(int, int), int>();
        return Search(worker: 0, used: 0);

        int Search(int worker, int used)
        {
            if (worker == workers.Length)
                return 0;

            if (!cache.TryGetValue((worker, used), out var result))
                result = int.MaxValue;
            else
                return result;

            for (var bike = 0; bike < bikes.Length; bike++)
            {
                if ((used & 1 << bike) != 0)
                    continue;

                var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                var next = Search(worker + 1, used | 1 << bike);
                result = Math.Min(result, distX + distY + next);
            }

            return cache[(worker, used)] = result;
        }
    }
}