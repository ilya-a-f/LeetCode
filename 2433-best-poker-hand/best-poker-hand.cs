public class Solution
{
    public string BestHand(int[] ranks, char[] suits) =>
    (
        suits.Distinct().Count(),
        ranks.GroupBy(r => r).Max(g => g.Count())
    )
    switch
    {
        (1, _) => "Flush",
        (_, 4) => "Three of a Kind",
        (_, 3) => "Three of a Kind",
        (_, 2) => "Pair",
        (_, _) => "High Card",
    };
}