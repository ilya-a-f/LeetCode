public class PhoneDirectory
{
    int freeSlots;
    BitArray slots;

    public PhoneDirectory(int maxNumbers)
    {
        freeSlots = maxNumbers;
        slots = new BitArray(maxNumbers, true);
    }
    
    public int Get()
    {
        if (freeSlots == 0)
            return -1;
        
        for (var i = 0; i < slots.Length; i++)
        {
            if (slots[i])
            {
                slots[i] = false;
                freeSlots -= 1;
                return i;                
            }
        }

        return -1;
    }
    
    public bool Check(int number)
    {
        return slots[number];
    }
    
    public void Release(int number)
    {
        slots[number] = true;
        freeSlots += 1;
    }
}

/**
 * Your PhoneDirectory object will be instantiated and called as such:
 * PhoneDirectory obj = new PhoneDirectory(maxNumbers);
 * int param_1 = obj.Get();
 * bool param_2 = obj.Check(number);
 * obj.Release(number);
 */