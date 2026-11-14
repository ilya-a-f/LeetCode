public class Solution
{
    public int GetKth(int lo, int hi, int k) => Enumerable
        .Range(lo, hi - lo + 1)
        .OrderBy(Power)
        .Skip(k - 1)
        .First();

    int Power(int x) => x == 1 ? 0 : (x % 2) switch
    {
        0 => 1 + Power(x / 2),
        1 => 1 + Power(3 * x + 1),
    };
}