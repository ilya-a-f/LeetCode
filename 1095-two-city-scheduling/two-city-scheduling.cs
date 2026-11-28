public class Solution
{
    public int TwoCitySchedCost(int[][] costs)
    {
        var result = 0;
        var n = costs.Length / 2;
        var (countA, countB) = (0, 0);
        var pq = new PriorityQueue<int, int>();

        for (var i = 0; i < costs.Length; i++)
        {
            var aCost = costs[i][0];
            var bCost = costs[i][1];
            pq.Enqueue(i, -Math.Abs(aCost - bCost));
        }

        while (pq.TryDequeue(out var i, out var _))
        {
            if (costs[i][0] < costs[i][1] && countA < n || countB >= n)
            {
                result += costs[i][0];
                countA += 1;
            }
            else
            {
                result += costs[i][1];
                countB += 1;
            }
        }

        return result;
    }
}