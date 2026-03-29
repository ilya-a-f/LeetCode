public class PhoneDirectory
{
    BitArray isEmpty;
    PriorityQueue<int, int> empty;

    public PhoneDirectory(int maxNumbers)
    {
        isEmpty = new BitArray(maxNumbers, true);
        empty = new PriorityQueue<int, int>(maxNumbers);
        var range = Enumerable.Range(0, maxNumbers).Select(i => (i, i));
        empty.EnqueueRange(range);
    }
    
    public int Get()
    {
        if (!empty.TryDequeue(out var number, out _))
            return -1;
        
        isEmpty[number] = false;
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
            empty.Enqueue(number, number);
        }
    }
}