public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        var m = bikes.Length;
        var n = workers.Length;
        var minDist = int.MaxValue;
        Search(worker: 0, used: 0, dist: 0);
        return minDist;

        void Search(int worker, int used, int dist)
        {
            if (worker == n || dist >= minDist)
            {
                minDist = Math.Min(dist, minDist);
                return;
            }

            for (var bike = 0; bike < m; bike++)
            {
                if ((used & 1 << bike) == 0)
                {
                    var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                    var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                    Search(worker + 1, used | 1 << bike, dist + distX + distY);
                }
            }
        }
    }
}