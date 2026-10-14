public class Solution
{
    static readonly IEqualityComparer<int[]> comparer =
	    EqualityComparer<int[]>.Create(
		    (a, b) => a.AsSpan().SequenceEqual(b),
		    a => HashCode.Combine(a[0], a[1], a[2]));


    public IList<IList<int>> ThreeSum(int[] nums)
    {
        var result = new HashSet<int[]>(comparer);
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (i == j)
                continue;

            var target = 0 - nums[i] - nums[j];

            if (!freq.TryGetValue(target, out var count))
                continue;
            
            count -= nums[i] == target ? 1 : 0;
            count -= nums[j] == target ? 1 : 0;

            if (count == 0)
                continue;

            var min = Math.Min(target, Math.Min(nums[i], nums[j]));
            var max = Math.Max(target, Math.Max(nums[i], nums[j]));
            result.Add([min, 0 - min - max, max]);
        }

        return result.ToList<IList<int>>();
    }
}