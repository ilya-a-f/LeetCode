public class Solution
{
    public int OpenLock(string[] deadends, string target)
    {
        var visited = deadends.Select(int.Parse).ToHashSet();
        var queue = new Queue<(int state, int turn)>();
        queue.Enqueue((state: int.Parse("0000"), turn: 0));
        var targetState = int.Parse(target);

        while (queue.Any())
        {
            var (state, turn) = queue.Dequeue();

            if (state == targetState)
                return turn;

            if (!visited.Add(state))
                continue;
                
            foreach (var next in NextStates(state))
                if (!visited.Contains(next))
                    queue.Enqueue((next, turn + 1));
        }

        return -1;
    }

    public IEnumerable<int> NextStates(int state)
    {
        var rank = 1000;

        while (rank > 0)
        {
            var d = state / rank % 10;
            yield return state - rank * d + rank * ((d + 1) % 10);
            yield return state - rank * d + rank * ((d + 9) % 10);
            rank /= 10;
        }
    }
}