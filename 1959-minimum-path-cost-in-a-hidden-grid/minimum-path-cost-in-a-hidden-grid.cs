public record struct Coords(int Row, int Col);

class Solution
{
    static (char Dir, char Back, int DeltaRow, int DeltaCol)[] Moves =
    [
        ('U', 'D', -1, 0),
        ('D', 'U', +1, 0),
        ('L', 'R', 0, -1),
        ('R', 'L', 0, +1),
    ];

    public int FindShortestPath(GridMaster master)
    {
        var grid = new Dictionary<Coords, int>();
        var start = new Coords(0, 0);
        var target = null as Coords?;
        grid[start] = 0;
        ExploreGrid(start);

        if (target.HasValue)
            return FindShortestPath();
        else
            return -1;

        void ExploreGrid(Coords curr)
        {
            if (master.isTarget())
                target = curr;

            foreach (var (dir, back, dr, dc) in Moves)
            {
                var next = new Coords(curr.Row + dr, curr.Col + dc);

                if (!grid.ContainsKey(next) && master.canMove(dir))
                {
                    grid[next] = master.move(dir);
                    ExploreGrid(next);
                    master.move(back);
                }
            }
        }

        int FindShortestPath()
        {
            var queue = new PriorityQueue<Coords, int>();
            var costs = new Dictionary<Coords, int>();
            queue.Enqueue(start, 0);
            costs[start] = 0;

            while (queue.TryDequeue(out var curr, out var currCost))
            {
                if (curr == target)
                    return currCost;

                var minCost = costs.GetValueOrDefault(curr, int.MaxValue);
                if (minCost != currCost)
                    continue;

                foreach (var (_, _, dr, dc) in Moves)
                {
                    var next = new Coords(curr.Row + dr, curr.Col + dc);
                    if (!grid.TryGetValue(next, out var cost))
                        continue;

                    var nextCost = currCost + cost;
                    var prevCost = costs.GetValueOrDefault(next, int.MaxValue);

                    if (prevCost > nextCost)
                    {
                        queue.Enqueue(next, nextCost);
                        costs[next] = nextCost;
                    }
                }
            }

            return -1;
        }
    }
}