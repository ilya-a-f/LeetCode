public class Solution
{
    static List<int> power = [];

    static int Power(int x)
    {
        while (x >= power.Count)
            power.Add(0);

        if (x == 1 || power[x] != 0)
            return power[x];

        return power[x] = (x % 2) switch
        {
            1 => 1 + Power(3 * x + 1),
            0 => 1 + Power(x / 2),
        };
    }

    public int GetKth(int lo, int hi, int k)
    {
        var n = hi - lo + 1;
        //power.EnsureCapacity(hi + 1);
        Span<int> nums = stackalloc int[n];

        for (var i = 0; i < n; i++)
            Power(nums[i] = lo + i);

        nums.Sort((a, b) =>
            power[a] - power[b] != 0 ?
            power[a] - power[b] : a - b);

        return nums[k - 1];
    }
}