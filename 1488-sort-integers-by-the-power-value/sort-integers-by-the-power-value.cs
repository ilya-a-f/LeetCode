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
        var nums = new List<int>();

        for (var num = lo; num <= hi; num++)
            nums.Add(num);

        nums.Sort((i, j) =>
        {
            var a = Power(i);
            var b = Power(j);
            return a != b ? a - b : i - j;
        });

        return nums[k - 1];
    }
}