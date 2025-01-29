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
        Array.ForEach(nums, num => Add(num));
    }

    public int Add(int val)
    {
        set.Add(val);
        dict.TryAdd(val, 0);
        dict[val]++;
        count++;

        if (count > limit && --dict[set.Min] == 0)
        {
            dict.Remove(set.Min);
            set.Remove(set.Min);
        }

        return set.Min;
    }
}