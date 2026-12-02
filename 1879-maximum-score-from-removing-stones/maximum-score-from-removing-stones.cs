public class Solution
{
    public int MaximumScore(int a, int b, int c)
    {
        var result = 0;
        Span<int> piles = stackalloc int[] { a, b, c };
        piles.Sort();

        while (piles[1] > 0)
        {
            var take = piles[1] != piles[0] ? piles[1] - piles[0] : 1;
            result += take;
            piles[1] -= take;
            piles[2] -= take;
            piles.Sort();
        }

        return result;
    }
}