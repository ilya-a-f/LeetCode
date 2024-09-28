public class MyCircularQueue
{
    private int[] items;
    private int start, count;

    public MyCircularQueue(int k)
    {
        start = count = 0;
        items = new int[k];
    }
    
    public bool EnQueue(int value)
    {
        if (count >= items.Length)
            return false;
        
        var index = (start + count) % items.Length;
        items[index] = value;
        count += 1;        
        return true;
    }
    
    public bool DeQueue()
    {
        if (count == 0)
            return false;
        
        start = (start + 1) % items.Length;
        count -= 1;
        return true;
    }
    
    public int Front()
    {
        if (count == 0)
            return -1;
        
        return items[start];
    }
    
    public int Rear()
    {
        if (count == 0)
            return -1;
        
        var index = (start + count - 1) % items.Length;
        return items[index];
    }
    
    public bool IsEmpty() => count == 0;
    
    public bool IsFull() => count >= items.Length;
}