public class PhoneDirectory
{
    HashSet<int> slots;

    public PhoneDirectory(int maxNumbers)
    {
        slots = Enumerable.Range(0, maxNumbers).ToHashSet();        
    }
    
    public int Get()
    {
        if (!slots.Any())
            return -1;
        
        var slot = slots.First();
        slots.Remove(slot);
        return slot;
    }
    
    public bool Check(int number)
    {
        return slots.Contains(number);        
    }
    
    public void Release(int number)
    {
        slots.Add(number);        
    }
}

/**
 * Your PhoneDirectory object will be instantiated and called as such:
 * PhoneDirectory obj = new PhoneDirectory(maxNumbers);
 * int param_1 = obj.Get();
 * bool param_2 = obj.Check(number);
 * obj.Release(number);
 */