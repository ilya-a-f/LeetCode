public class KthLargest
{
    int count;
    int limit;
    Dictionary<int, int> dict = new();
    SortedSet<int> set = new();

    public KthLargest(int k, int[] nums)
    {
        count = 0;
        limit = k;
        Array.ForEach(nums, num => Add(num));
    }

    public int Add(int val)
    {
        dict.TryAdd(val, 0);

        if (count < limit)
        {
            dict[val] += 1;
            count += 1;
            set.Add(val);
        }
        else if (val > set.Min)
        {
            var min = set.Min;
            if (--dict[min] == 0)
                set.Remove(min);

            dict[val] += 1;
            set.Add(val);
        }

        return set.Min;
    }
}