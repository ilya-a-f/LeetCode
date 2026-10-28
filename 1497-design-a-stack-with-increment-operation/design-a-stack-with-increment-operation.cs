public class CustomStack
{
    public record struct Item(int Init, int Diff)
    {
        public int Inc(int inc) => Diff += inc;
        public int Value => Init + Diff;
    }

    Item[] stack;
    int count = 0;

    public CustomStack(int maxSize) => stack = new Item[maxSize];

    public void Push(int x)
    {
        if (count < stack.Length)
            stack[count++] = new(x, 0);
    }

    public int Pop()
    {
        if (count == 0)
            return -1;

        if (count >= 2)
        {
            var diff = stack[count - 1].Diff;
            stack[count - 2].Inc(diff);
        }

        return stack[--count].Value;
    }

    public void Increment(int k, int val)
    {
        var i = Math.Min(k, count);
        if (i > 0)
            stack[i - 1].Inc(val);
    }
}