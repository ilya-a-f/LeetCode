public class CustomStack
{
    record struct Item(int Init, int Inc)
    {
        public int Value => Init + Inc;
    }

    int count;
    Item[] store;

    public CustomStack(int maxSize)
    {
        store = new Item[maxSize];
    }

    public void Push(int x)
    {
        if (count < store.Length)
            store[count++] = new(x, 0);
    }

    public int Pop()
    {
        if (count == 0)
            return -1;

        if (count >= 2)
        {
            var inc = store[count - 1].Inc;
            store[count - 2].Inc += inc;
        }

        return store[--count].Value;
    }

    public void Increment(int k, int val)
    {
        var i = Math.Min(k, count) - 1;
        if (i >= 0)
            store[i].Inc += val;
    }
}