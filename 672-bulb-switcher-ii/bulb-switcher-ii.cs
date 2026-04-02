public class Solution
{
    const int Button1 = 0b1111_1111;
    const int Button2 = 0b1010_1010;
    const int Button3 = 0b0101_0101;
    const int Button4 = 0b0100_1001;

    public int FlipLights(int n, int presses)
    {
        n = Math.Sign(n / 6) * 6 + n % 6;
        var bulbs = (1 << n) - 1;
        var queue = new Queue<int>();
        var visited = new HashSet<int>();
        queue.Enqueue(bulbs);

        for (var press = 0; press < presses; press++)
        {
            visited.Clear();

            for (var count = queue.Count; count > 0; count--)
            {
                var state = queue.Dequeue();
                TryButton(state ^ Button1);
                TryButton(state ^ Button2);
                TryButton(state ^ Button3);
                TryButton(state ^ Button4);
            }
        }

        return queue.Count;

        void TryButton(int state)
        {
            state &= bulbs;
            if (visited.Add(state))
                queue.Enqueue(state);
        }
    }
}