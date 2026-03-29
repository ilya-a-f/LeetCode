public class PhoneDirectory
{
    BitArray isEmpty;
    SortedSet<int> empty;

    public PhoneDirectory(int maxNumbers)
    {
        var range = Enumerable.Range(0, maxNumbers);
        isEmpty = new BitArray(maxNumbers, true);
        empty = new SortedSet<int>(range);
    }
    
    public int Get()
    {
        if (empty.Count == 0)
            return -1;
        
        var number = empty.Min;
        isEmpty[number] = false;
        empty.Remove(number);
        return number;
    }
    
    public bool Check(int number)
    {
        return isEmpty[number];
    }
    
    public void Release(int number)
    {
        if (!isEmpty[number])
        {
            isEmpty[number] = true;
            empty.Add(number);
        }
    }
}