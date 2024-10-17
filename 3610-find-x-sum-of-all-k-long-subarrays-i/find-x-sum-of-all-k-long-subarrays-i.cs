public class Solution
{
    public int[] FindXSum(int[] nums, int k, int x)
    {
        var comparer = Comparer<(int, int)>.Create((a, b) => b.CompareTo(a));
        var result = new List<int>();
        var freq = new Dictionary<int, int>();
        var set = new SortedSet<(int, int)>(comparer);

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);
            set.Remove((freq[nums[i]], nums[i]));
            set.Add(( ++freq[nums[i]], nums[i]));

            if (i - k >= 0)
            {
                set.Remove((freq[nums[i - k]]--, nums[i - k]));
                if (freq[nums[i - k]] != 0)
                    set.Add((freq[nums[i - k]], nums[i - k]));
            }

            if (i >= k - 1)
            {
                var xsum = set.Take(x).Sum(kv => kv.Item1 * kv.Item2);
                result.Add(xsum);
            }
        }

        return result.ToArray();
    }
}