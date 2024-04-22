public class Solution
{
    public int OpenLock(string[] deadends, string target)
    {
        var visited = new HashSet<string>();
        visited.UnionWith(deadends);

        var queue = new Queue<string>();
        queue.Enqueue("0000");

        var turn = -1;

        while (queue.Any())
        {
            turn += 1;
            var count = queue.Count;

            for (var i = 0; i < count; i++)
            {
                var state = queue.Dequeue();
                Console.WriteLine($"turn={turn} state={state}");

                if (state == target)
                    return turn;

                if (!visited.Add(state))
                    continue;
                
                foreach (var next in NextTurns(state))
                {
                    if (!visited.Contains(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }
        }

        return -1;
    }

    public IEnumerable<string> NextTurns(string state)
    {
        var arr = state.ToCharArray();

        for (var i = 0; i < arr.Length; i++)
        {
            var digit = arr[i];

            arr[i] = (char)((digit - '0' + 1 + 10) % 10 + '0');
            yield return new string(arr);

            arr[i] = (char)((digit - '0' - 1 + 10) % 10 + '0');
            yield return new string(arr);

            arr[i] = digit;
        }
    }
}