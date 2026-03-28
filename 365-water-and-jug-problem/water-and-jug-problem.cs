public class Solution
{
    public bool CanMeasureWater(int x, int y, int target)
    {
        if (x + y < target)
            return false;

        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));
        visited.Add((0, 0));

        while (queue.TryDequeue(out var next))
        {
            var (curX, curY) = next;
            var addX = Math.Min(x - curX, curY);
            var addY = Math.Min(y - curY, curX);

            var operations = new[]
            {
                // Fill either jug completely with water
                (x, curY), (curX, y), 
                // Completely empty either jug
                (0, curY), (curX, 0),
                // Pour water from one jug into another:
                (curX + addX, curY - addX),
                (curX - addY, curY + addY),
            };

            foreach (var (newX, newY) in operations)
            {
                if (newX + newY == target)
                    return true;
                
                if (visited.Add((newX, newY)))
                    queue.Enqueue((newX, newY));
            }
        }

        return false;
    }
}