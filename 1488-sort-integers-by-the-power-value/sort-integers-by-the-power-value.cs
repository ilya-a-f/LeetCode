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
            0 => Power(x / 2) + 1,
        };
    }

    public int GetKth(int lo, int hi, int k)
    {
        var nums = new List<int>(hi - lo + 1);

        for (var num = lo; num <= hi; num++)
            nums.Add(num);

        nums.Sort(static (i, j) =>
        {
            var (a, b) = (Power(i), Power(j));
            return a != b ? a - b : i - j;
        });

        return nums[k - 1];
    }
}