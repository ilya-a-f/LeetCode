public class Solution
{
    public bool HasGroupsSizeX(int[] deck) => deck
        .GroupBy(c => c)
        .Select(gr => gr.Count())
        .Aggregate((a, n) => GCD(a, n)) != 1;

    public int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}