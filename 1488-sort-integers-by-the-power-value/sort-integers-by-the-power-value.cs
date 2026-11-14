public class Solution
{
    static List<int> power = [0, 0];

    static int Power(int x)
    {
        power.EnsureCapacity(x + 1);
        var n = Math.Max(x - power.Count + 1, 0);
        var range = Enumerable.Repeat(-1, n);
        power.AddRange(range);

        if (power[x] != -1)
            return power[x];

        return power[x] = (x % 2) switch
        {
            1 => Power(3 * x + 1) + 1,
            0 => Power(x / 2) + 1,
        };
    }

    public int GetKth(int lo, int hi, int k)
    {
        var n = hi - lo + 1;
        Span<int> nums = stackalloc int[n];

        for (var i = 0; i < n; i++)
            Power(nums[i] = lo + i);

        nums.Sort((a, b) =>
            power[a] - power[b] != 0 ?
            power[a] - power[b] : a - b);

        return nums[k - 1];
    }
}