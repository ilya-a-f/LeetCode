using static System.Runtime.InteropServices.CollectionsMarshal;

public class CustomStack
{
    public record struct Item(int Val, int Diff)
    {
        public int Inc(int inc) => Diff += inc;
        public int Value => Val + Diff;
    }

    Item[] stack;
    int count;

    public CustomStack(int maxSize)
    {
        stack = new Item[maxSize];
    }

    public void Push(int x)
    {
        if (count < stack.Length)
            stack[count++] = new(x, 0);
    }

    public int Pop()
    {
        if (count == 0)
            return -1;

        if (count > 1)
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