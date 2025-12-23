public class Solution
{
    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        var visited = new HashSet<int>();
        var stack = new Stack<int>();
        visited.Add(0);
        stack.Push(0);

        while(stack.TryPop(out var room))
        {
            foreach (var next in rooms[room])
            {
                if (visited.Add(next))
                    stack.Push(next);
            }
        }

        return visited.Count == rooms.Count;
    }
}