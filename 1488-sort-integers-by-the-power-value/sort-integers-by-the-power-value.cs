public class Solution
{
    static Dictionary<int, int> power = new() { [1] = 0 };

    static int Power(int x)
    {
        if (power.TryGetValue(x, out var p))
            return p;

        return power[x] = (x % 2) switch
        {
            1 => Power(3 * x + 1) + 1,
            _ => Power(x / 2) + 1,
        };
    }

    public int GetKth(int lo, int hi, int k)
    {
        var n = hi - lo + 1;
        Span<int> nums = stackalloc int[n];

        for (var i = 0; i < n; i++)
            Power(nums[i] = lo + i);

        nums.Sort((i, j) =>
        {
            var a = power[i];
            var b = power[j];
            return a != b ? a - b : i - j;
        });

        return nums[k - 1];
    }
}