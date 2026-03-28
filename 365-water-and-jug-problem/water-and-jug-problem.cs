public class Solution
{
    public bool CanMeasureWater(int x, int y, int target)
    {
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));
        visited.Add((0, 0));

        while (queue.TryDequeue(out var next))
        {
            var (currX, currY) = next;
            var diffX = Math.Min(x - currX, currY);
            var diffY = Math.Min(y - currY, currX);
            
            var operations = new[]
            {
                (x, currY), (currX, y), // Fill either jug completely with water
                (0, currY), (currX, 0), // Completely empty either jug
                // Pour water from one jug into another:
                (currX + diffX, currY - diffX),
                (currX - diffY, currY + diffY),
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