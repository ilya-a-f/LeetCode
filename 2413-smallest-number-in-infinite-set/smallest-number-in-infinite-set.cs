public class SmallestInfiniteSet
{
    SortedSet<int> set = new();
    int limit = 1;

    public SmallestInfiniteSet()
    {
    }
    
    public int PopSmallest()
    {
        if (set.Count > 0)
        {
            var min = set.Min;
            set.Remove(min);
            return min;
        }

        return limit++;
    }
    
    public void AddBack(int num)
    {
        if (num >= limit)
            return;
        
        set.Add(num);
    }
}

/**
 * Your SmallestInfiniteSet object will be instantiated and called as such:
 * SmallestInfiniteSet obj = new SmallestInfiniteSet();
 * int param_1 = obj.PopSmallest();
 * obj.AddBack(num);
 */