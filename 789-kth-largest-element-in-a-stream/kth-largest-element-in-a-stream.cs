public class KthLargest
{
    int count;
    int limit;
    SortedSet<int> set;
    Dictionary<int, int> dict;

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
        count++;
        set.Add(val);
        dict[val] = dict.GetValueOrDefault(val) + 1;
        var min = set.Min;

        if (count > limit)
        {
            --count;
            --dict[min];

            if (dict[min] == 0)
            {
                dict.Remove(min);
                set.Remove(min);
            }
        }
    }
}