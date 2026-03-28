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
            var addX = Math.Min(x - currX, currY);
            var addY = Math.Min(y - currY, currX);
            
            Span<(int, int)> operations = stackalloc (int, int)[]
            {
                // Fill either jug completely with water
                (x, currY), (currX, y), 
                // Completely empty either jug
                (0, currY), (currX, 0),
                // Pour water from one jug into another:
                (currX + addX, currY - addX),
                (currX - addY, currY + addY),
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