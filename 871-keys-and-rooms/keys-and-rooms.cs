public class Solution
{
    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        var queue = new Queue<int>([0]);
        var visited = new HashSet<int>([0]);

        while (visited.Count != rooms.Count &&
            queue.TryDequeue(out var room))
        {
            foreach (var next in rooms[room])
            {
                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return visited.Count == rooms.Count;
    }
}