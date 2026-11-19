public class SmallestInfiniteSet
{
    int limit = 1;
    SortedSet<int> set = new();

    public SmallestInfiniteSet() { }

    public int PopSmallest()
    {
        if (set.Count == 0)
            return limit++;

        var min = set.Min;
        set.Remove(min);
        return min;
    }

    public void AddBack(int num)
    {
        if (num >= limit || !set.Add(num))
            return;

        while (set.Contains(limit - 1))
        {
            set.Remove(limit - 1);
            limit = limit - 1;
        }
    }
}