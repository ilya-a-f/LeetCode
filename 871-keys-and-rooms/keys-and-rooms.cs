public class Solution
{
    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        var n = rooms.Count;
        var visited = new HashSet<int>(n);
        var stack = new Stack<int>(n);
        stack.Push(0);

        while(stack.TryPop(out var room))
        {
            visited.Add(room);
            foreach (var next in rooms[room])
            {
                if (visited.Add(next))
                    stack.Push(next);
            }
        }

        return visited.Count == n;
    }
}