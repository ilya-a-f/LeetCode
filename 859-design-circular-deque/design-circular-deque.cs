public class MyCircularDeque
{
    private int[] items;
    private int start, count;

    public MyCircularDeque(int k)
    {
        start = count = 0;
        items = new int[k];
    }

    public bool InsertFront(int value)
    {
        if (count >= items.Length)
            return false;

        start = (start - 1 + items.Length) % items.Length;
        items[start] = value;
        count += 1;
        return true;
    }

    public bool InsertLast(int value)
    {
        if (count >= items.Length)
            return false;

        var index = (start + count) % items.Length;
        items[index] = value;
        count += 1;
        return true;
    }

    public bool DeleteFront()
    {
        if (count == 0)
            return false;

        start = (start + 1) % items.Length;
        count -= 1;
        return true;
    }

    public bool DeleteLast()
    {
        if (count == 0)
            return false;

        count -= 1;
        return true;
    }

    public int GetFront() => count == 0 ? -1 : items[start];

    public int GetRear() => count == 0 ? -1 : items[(start + count - 1) % items.Length];

    public bool IsEmpty() => count == 0;

    public bool IsFull() => count >= items.Length;
}