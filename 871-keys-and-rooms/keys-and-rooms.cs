public class Solution
{
    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(0);

        while (queue.TryDequeue(out var room))
        {
            visited.Add(room);
            foreach (var next in rooms[room])
            {
                if (!visited.Contains(next))
                    queue.Enqueue(next);
            }
        }

        return visited.Count == rooms.Count;
    }
}