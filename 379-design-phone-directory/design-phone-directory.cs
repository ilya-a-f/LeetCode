public class PhoneDirectory
{
    BitArray slots;
    PriorityQueue<int, int> freeSlots;

    public PhoneDirectory(int maxNumbers)
    {
        slots = new(maxNumbers, true);
        freeSlots = new(maxNumbers);
        var range = Enumerable.Range(0, maxNumbers).Select(i => (i, i));
        freeSlots.EnqueueRange(range);
    }
    
    public int Get()
    {
        if (!freeSlots.TryDequeue(out var slot, out _))
            return -1;
        
        slots[slot] = false;
        return slot;
        
    }
    
    public bool Check(int number)
    {
        return slots[number];
    }
    
    public void Release(int number)
    {
        if (!slots[number])
        {
            freeSlots.Enqueue(number, number);
            slots[number] = true;
        }
    }
}

/**
 * Your PhoneDirectory object will be instantiated and called as such:
 * PhoneDirectory obj = new PhoneDirectory(maxNumbers);
 * int param_1 = obj.Get();
 * bool param_2 = obj.Check(number);
 * obj.Release(number);
 */