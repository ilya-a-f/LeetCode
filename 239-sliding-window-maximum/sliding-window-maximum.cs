public class Solution
{
    record struct Freq(int Value, int Count);
    static IComparer<Freq> comparer =
        Comparer<Freq>.Create((a, b) => a.Value - b.Value);

    public int[] MaxSlidingWindow(int[] nums, int k)
    {
        var comparer = Comparer<int>.Create((a, b) => b - a);
        var dict = new SortedDictionary<int, int>(comparer);
        var result = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            dict.TryAdd(nums[i], 0);
            dict[nums[i]] += 1;

            if (i - k >= 0 && --dict[nums[i - k]] == 0)
                dict.Remove(nums[i - k]);

            if (i >= k - 1)
                result.Add(dict.Keys.First());
        }

        return result.ToArray();
    }
}