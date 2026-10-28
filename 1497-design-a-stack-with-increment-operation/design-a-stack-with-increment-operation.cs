public class CustomStack
{
    record struct Item(int Init, int Inc)
    {
        public int Value => Init + Inc;
    }

    Item[] stack;
    int count = 0;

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
        switch (count)
        {
            case 0:
                return -1;

            case 1:
                return stack[--count].Value;

            default:
                var inc = stack[count - 1].Inc;
                stack[count - 2].Inc += inc;
                return stack[--count].Value;
        }
    }

    public void Increment(int k, int val)
    {
        var i = Math.Min(k, count) - 1;
        if (i >= 0)
            stack[i].Inc += val;
    }
}