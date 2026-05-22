using Position = (int X, int Y);

public class Solution
{
    public int MinimumCost(int[] start, int[] target, int[][] specialRoads)
    {
        var roads = specialRoads
            .Where(r => r[4] < GetCost((r[0], r[1]), (r[2], r[3])))
            .ToArray();

        var queue = new PriorityQueue<Position, int>();
        var costs = new Dictionary<Position, int>();
        var targetPos = (target[0], target[1]);
        var startPos = (start[0], start[1]);
        queue.Enqueue(startPos, 0);
        costs[startPos] = 0;

        while (queue.TryDequeue(out var currPos, out var currCost))
        {
            if (currPos == targetPos)
                return currCost;

            if (costs[currPos] < currCost)
                continue;

            var targetCost = GetCost(currPos, targetPos);
            TryEnqueue(targetPos, currCost + targetCost);

            foreach (var road in roads)
            {
                var begPos = (road[0], road[1]);
                var endPos = (road[2], road[3]);
                var begCost = GetCost(currPos, begPos);
                var endCost = currCost + begCost + road[4];
                TryEnqueue(endPos, endCost);
            }
        }

        throw new Exception("Unreachable code");

        static int GetCost(Position a, Position b) =>
            Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

        void TryEnqueue(Position pos, int cost)
        {
            if (!costs.TryGetValue(pos, out var val) || val > cost)
            {
                queue.Enqueue(pos, cost);
                costs[pos] = cost;
            }
        }
    }
}