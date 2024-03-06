public class Solution
{
    public string BestHand(int[] ranks, char[] suits)
    {
        var suitsNum = suits.Distinct().Count();
        var sameRank = ranks.GroupBy(r => r).Max(g => g.Count());

        return (suitsNum, sameRank) switch
        {
            (1, _) => "Flush",
            (_, 3) or (_, 4) => "Three of a Kind",
            (_, 2) => "Pair",
            (_, _) => "High Card",
        };
    }
}