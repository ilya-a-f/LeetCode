public class KthLargest
{
    int count;
    int limit;
    SortedSet<int> set = new();
    Dictionary<int, int> dict = new();

    public KthLargest(int k, int[] nums)
    {
        count = 0;
        limit = k;
        dict = new(k);
        set = new();
        Array.ForEach(nums, AddInternal);
    }

    public int Add(int val)
    {
        AddInternal(val);
        return set.Min;
    }

    private void AddInternal(int val)
    {
        set.Add(val);
        dict.TryAdd(val, 0);
        dict[val]++;
        count++;

        var min = set.Min;

        if (count > limit && --dict[min] == 0)
        {
            dict.Remove(min);
            set.Remove(min);
        }
    }
}