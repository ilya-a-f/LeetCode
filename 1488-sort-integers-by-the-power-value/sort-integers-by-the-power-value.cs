public class Solution
{
    static List<int> power = [0, 0];

    static int Power(int x)
    {
        while (x >= power.Count)
            power.Add(-1);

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
        {
            nums[i] = lo + i;
            Power(nums[i]);
        }

        nums.Sort((a, b) =>
            power[a] - power[b] != 0 ?
            power[a] - power[b] : a - b);

        return nums[k - 1];
    }
}