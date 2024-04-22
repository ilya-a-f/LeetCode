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
        var (d1, d2, d3, d4) = (state / 1000 % 10, state / 100 % 10, state / 10 % 10, state % 10);

        yield return ToState((d1 + 1) % 10, d2, d3, d4);
        yield return ToState((d1 + 9) % 10, d2, d3, d4);

        yield return ToState(d1, (d2 + 1) % 10, d3, d4);
        yield return ToState(d1, (d2 + 9) % 10, d3, d4);
              
        yield return ToState(d1, d2, (d3 + 1) % 10, d4);
        yield return ToState(d1, d2, (d3 + 9) % 10, d4);

        yield return ToState(d1, d2, d3, (d4 + 1) % 10);
        yield return ToState(d1, d2, d3, (d4 + 9) % 10);

        int ToState(int d1, int d2, int d3, int d4) => d1 * 1000 + d2 * 100 + d3 * 10 + d4;
    }
}