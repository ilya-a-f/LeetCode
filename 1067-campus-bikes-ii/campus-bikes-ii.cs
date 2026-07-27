public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        var m = bikes.Length;
        var used = new bool[m];
        var n = workers.Length;
        var result = int.MaxValue;
        Search(worker: 0, dist: 0);
        return result;

        void Search(int worker, int dist)
        {
            if (worker == workers.Length || dist >= result)
            {
                result = Math.Min(dist, result);
                return;
            }

            for (var bike = 0; bike < bikes.Length; bike++)
            {
                if (used[bike])
                    continue;

                used[bike] = true;
                var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                Search(worker + 1, dist + distX + distY);
                used[bike] = false;
            }
        }
    }
}