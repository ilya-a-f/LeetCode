using Entry = (int count, int num);

public class Solution
{
    static readonly IComparer<Entry> comparer =
        Comparer<Entry>.Create((a, b) => b.CompareTo(a));

    public int[] FindXSum(int[] nums, int k, int x)
    {
        var freq = new Dictionary<int, int>();
        var answer = new int[nums.Length - k + 1];
        var sorted = new SortedSet<Entry>(comparer);

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);
            sorted.Remove((freq[nums[i]], nums[i]));
            sorted.Add((++ freq[nums[i]], nums[i]));

            if (i - k >= 0)
            {
                sorted.Remove((freq[nums[i - k]], nums[i - k]));
                sorted.Add((-- freq[nums[i - k]], nums[i - k]));
            }

            if (i - k + 1 >= 0)
            {
                var xsum = sorted.Take(x).Sum(f => f.count * f.num);
                answer[i - k + 1] = xsum;
            }
        }

        return answer;
    }
}