using System.Diagnostics;

public class KthLargest
{
    int count;
    int limit;
    SortedDictionary<int, int> dict;

    public KthLargest(int k, int[] nums)
    {
        count = 0;
        limit = k;
        dict = new();
        Array.ForEach(nums, AddInternal);
    }

    public int Add(int val)
    {
        AddInternal(val);
        return dict.Keys.First();
    }

    private void AddInternal(int val)
    {
        dict.TryAdd(val, 0);
        dict[val] += 1;
        count++;

        if (count > limit)
        {
            count -= 1;
            var min = dict.Keys.First();
            if (--dict[min] == 0)
                dict.Remove(min);
        }

        Debug.Assert(dict.Count <= limit);
    }
}