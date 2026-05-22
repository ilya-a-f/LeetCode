using System;
using System.Collections.Generic;
using Position = (int X, int Y);

public class Solution
{
    public int MinimumCost(int[] start, int[] target, int[][] specialRoads)
    {
        var queue = new PriorityQueue<Position, int>();
        var costs = new Dictionary<Position, int>();
        var targetPos = (target[0], target[1]);
        var startPos = (start[0], start[1]);

        // Preprocess to filter useless roads and prevent redundant array indexing/tuple allocations
        var validRoads = new List<(Position Beg, Position End, int Cost)>(specialRoads.Length);
        foreach (var road in specialRoads)
        {
            var beg = (road[0], road[1]);
            var end = (road[2], road[3]);
            // Only keep special roads that actually save cost compared to direct walking
            if (road[4] < GetCost(beg, end))
            {
                validRoads.Add((beg, end, road[4]));
            }
        }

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

            // Iterate over cached, valid roads instead of the raw multidimensional array
            foreach (var road in validRoads)
            {
                var begCost = GetCost(currPos, road.Beg);
                var endCost = currCost + begCost + road.Cost;
                TryEnqueue(road.End, endCost);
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