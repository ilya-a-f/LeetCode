public class Solution
{
    public int OpenLock(string[] deadends, string target)
    {
        var visited = new HashSet<int>();
        foreach (var deadend in deadends)
            visited.Add(int.Parse(deadend));

        var queue = new Queue<(int state, int turn)>();
        queue.Enqueue((state: 0000, turn: 0));
        var targetInt = int.Parse(target);

        while (queue.Any())
        {
            var (state, turn) = queue.Dequeue();

            if (state == targetInt)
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
        var arr = state.ToString("D4").ToCharArray();
        for (var i = 0; i < 4; i++)
        {
            var digit = arr[i];

            arr[i] = (char)((digit - '0' + 1 + 10) % 10 + '0');
            yield return int.Parse(new string(arr));

            arr[i] = (char)((digit - '0' - 1 + 10) % 10 + '0');
            yield return int.Parse(new string(arr));

            arr[i] = digit;
        }
    }
}