public class MyCircularDeque
{
    int index;
    int count;
    int[] items;

    public MyCircularDeque(int k)
    {
        items = new int[k];        
    }
    
    public bool InsertFront(int value)
    {
        if (count >= items.Length)
            return false;

        index = (index + items.Length - 1) % items.Length;
        items[index] = value;
        count += 1;
        Console.WriteLine($"inFront({value}) " +string.Join(',', items) + $" index={index} count={count}");
        return true;
    }
    
    public bool InsertLast(int value)
    {
        if (count >= items.Length)
            return false;
        
        items[(index + count) % items.Length] = value;
        count += 1;
        Console.WriteLine($"inLast({value}) " +string.Join(',', items) + $" index={index} count={count}");
        return true;
    }
    
    public bool DeleteFront()
    {
        if (count == 0)
            return false;
        
        index = (index + 1) % items.Length;
        Console.WriteLine($"delFront " + string.Join(',', items) + $" index={index} count={count}");
        count -= 1;
        return true;
    }
    
    public bool DeleteLast()
    {
        if (count == 0)
            return false;
        
        count -= 1;
        Console.WriteLine($"delLast " + string.Join(',', items) + $" index={index} count={count}");
        return true;        
    }
    
    public int GetFront() => count == 0 ? -1 : items[index];
    
    public int GetRear() => count == 0 ? -1 : items[(index + count - 1) % items.Length];
    
    public bool IsEmpty() => count == 0;
    
    public bool IsFull() => count >= items.Length;
}