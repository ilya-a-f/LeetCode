public class Solution
{
    const int Button1 = 0b_1111_1111_1111;
    const int Button2 = 0b_1010_1010_1010;
    const int Button3 = 0b_0101_0101_0101;
    const int Button4 = 0b_0010_0100_1001;

    public int FlipLights(int n, int presses)
    {
        n = (n < 6 ? 0 : 6) + (n % 6);
        var bulbs = (1 << n) - 1;
        var visited = new HashSet<int>([bulbs]);
        var queue = new Queue<int>([bulbs]);

        for (var press = 0; press < presses; press++)
        {
            visited.Clear();

            for (var count = queue.Count; count > 0; count--)
            {
                var state = queue.Dequeue();
                TryButton(Button1, state);
                TryButton(Button2, state);
                TryButton(Button3, state);
                TryButton(Button4, state);
            }
        }

        return queue.Count;

        void TryButton(int button, int state)
        {
            state ^= button;
            state &= bulbs;

            if (visited.Add(state))
                queue.Enqueue(state);
        }
    }
}