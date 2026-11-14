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
            0 => 1 + Power(x / 2),
            1 => 1 + Power(3 * x + 1),
        };
    }

    public int GetKth(int lo, int hi, int k) => Enumerable
        .Range(lo, hi - lo + 1)
        .OrderBy(Power)
        .Skip(k - 1)
        .First();
}