public class Solution
{
    public string BestHand(int[] ranks, char[] suits) =>
    (
        ranks.GroupBy(r => r).Max(g => g.Count()),
        suits.GroupBy(s => s).Max(g => g.Count())
    )
    switch
    {
        (_, 5) => "Flush",
        (>= 3, _) => "Three of a Kind",
        (2, _) => "Pair",
        (1, _) => "High Card",
    };
}