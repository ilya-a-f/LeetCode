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

    public IEnumerable<int> NextStates(int s)
    {
        var ranks = new int[] { 1000, 100, 10, 1};
        
        foreach (var rank in ranks)
        {
            var d = s / rank % 10;
            if (d == 9)
                yield return s - 9 * rank;
            else
                yield return s + 1 * rank;
            
            if (d == 0)
                yield return s + 9 * rank;
            else
                yield return s - 1 * rank;
        }
    }
}