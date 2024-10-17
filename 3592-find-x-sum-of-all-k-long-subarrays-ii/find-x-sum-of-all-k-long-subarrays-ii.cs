using Entry = (int count, int num);

public class Solution
{
    public long[] FindXSum(int[] nums, int k, int x)
    {
        var top = new XSortedSet();
        var bot = new XSortedSet();
        var freq = new Dictionary<int, int>();
        var answer = new long[nums.Length - k + 1];

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);
            ExpandWindow(nums[i]);

            if (i - k >= 0)
                ShrinkWindow(nums[i - k]);

            if (i - k + 1 >= 0)
                answer[i - k + 1] = top.XSum;
        }

        return answer;

        void ExpandWindow(int num)
        {
            var rem = (  freq[num], num);
            var add = (++freq[num], num);

            bot.Remove(rem);
            top.Remove(rem);
            top.Add(add);

            if (top.Count > x)
            {
                var min = top.Min;
                top.Remove(min);
                bot.Add(min);
            }
        }

        void ShrinkWindow(int num)
        {
            var rem = (  freq[num], num);
            var add = (--freq[num], num);

            bot.Remove(rem);
            top.Remove(rem);
            bot.Add(add);

            if (top.Count < x && bot.Count > 0)
            {
                var max = bot.Max;
                bot.Remove(max);
                top.Add(max);
            }
        }
    }
}

public class XSortedSet
{
    public long XSum { get; private set; }

    public SortedSet<Entry> sorted { get; } = new();

    public int Count => sorted.Count;

    public Entry Min => sorted.Min;

    public Entry Max => sorted.Max;

    public void Add(Entry entry)
    {
        if (sorted.Add(entry))
            XSum += 1L * entry.count * entry.num;
    }

    public void Remove(Entry entry)
    {
        if (sorted.Remove(entry))
            XSum -= 1L * entry.count * entry.num;
    }
}