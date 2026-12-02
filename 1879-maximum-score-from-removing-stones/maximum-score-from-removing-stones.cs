public class Solution
{
    public int MaximumScore(int a, int b, int c)
    {
        var result = 0;
        Span<int> piles = stackalloc int[] { a, b, c };
        Sort(piles);

        if (piles[2] > piles[0] + piles[1])
            return piles[0] + piles[1];
        else
            return (piles[0] + piles[1] + piles[2]) / 2;

        // while (piles[1] > 0)
        // {

        //     if (piles[0] == piles[2])
        //         return result + (piles[0] + piles[1] + piles[2]) / 2;

        //     var take = piles[1] != piles[0] ? piles[1] - piles[0] : 1;
        //     result += take;
        //     piles[1] -= take;
        //     piles[2] -= take;
        //     Sort(piles);
        // }

        return result;

        static void Sort(Span<int> span)
        {
            var max = Math.Max(span[0], Math.Max(span[1], span[2]));
            var min = Math.Min(span[0], Math.Min(span[1], span[2]));
            var mid = span[0] + span[1] + span[2] - max - min;
            span[0] = min;
            span[1] = mid;
            span[2] = max;
        }
    }
}