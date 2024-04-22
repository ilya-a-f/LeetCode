using State = System.ValueTuple<int, int, int, int>;

public class Solution
{
    public int OpenLock(string[] deadends, string target)
    {
        var visited = deadends.Select(ParseState).ToHashSet();
        var queue = new Queue<(State state, int turn)>();
        queue.Enqueue((state: ParseState("0000"), turn: 0));
        var targetState = ParseState(target);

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

    public State ParseState(string state)
    {
        var num = int.Parse(state);
        return (num / 1000 % 10, num / 100 % 10, num / 10 % 10, num % 10);
    }


    public IEnumerable<State> NextStates(State state)
    {
        var (d1, d2, d3, d4) = state;

        yield return ((d1 + 1) % 10, d2, d3, d4);
        yield return ((d1 + 9) % 10, d2, d3, d4);

        yield return (d1, (d2 + 1) % 10, d3, d4);
        yield return (d1, (d2 + 9) % 10, d3, d4);
              
        yield return (d1, d2, (d3 + 1) % 10, d4);
        yield return (d1, d2, (d3 + 9) % 10, d4);

        yield return (d1, d2, d3, (d4 + 1) % 10);
        yield return (d1, d2, d3, (d4 + 9) % 10);
    }
}