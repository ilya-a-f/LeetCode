public class Solution
{
    record struct Entry(int freq, int val) : IComparable<Entry>
    {
        public int CompareTo(Entry other) =>
            this.freq == other.freq ?
                other.val - this.val : other.freq - this.freq;
    }

    static readonly IComparer<(int, int)> comparer =
        Comparer<(int, int)>.Create((a, b) => b.CompareTo(a));

    public int[] FindXSum(int[] nums, int k, int x)
    {
        var result = new List<int>();
        var freq = new Dictionary<int, int>();
        var set = new SortedSet<Entry>();

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);
            set.Remove(new (freq[nums[i]], nums[i]));
            set.Add(new (++ freq[nums[i]], nums[i]));

            if (i - k >= 0)
            {
                set.Remove(new (freq[nums[i - k]], nums[i - k]));
                set.Add(new (-- freq[nums[i - k]], nums[i - k]));
            }

            if (i >= k - 1)
            {
                var xsum = set.Take(x).Sum(f => f.freq * f.val);
                result.Add(xsum);
            }
        }

        return result.ToArray();
    }
}