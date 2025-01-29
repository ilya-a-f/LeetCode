using System.Diagnostics;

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
        set = new();
        dict = new(k);
        Array.ForEach(nums, AddInternal);
    }

    public int Add(int val)
    {
        AddInternal(val);
        return set.Min;
    }

    private void AddInternal(int val)
    {
        var min = set.Min;

        if (count < limit)
        {
            count++;
            set.Add(val);
            dict[val] = dict.GetValueOrDefault(val) + 1;
        }
        else if (val > min)
        {
            set.Add(val);
            dict[val] = dict.GetValueOrDefault(val) + 1;

            if (--dict[min] == 0)
            {
                dict.Remove(min);
                set.Remove(min);
            }
        }

        Debug.Assert(set.Count <= limit);
        Debug.Assert(dict.Count <= limit);
    }
}