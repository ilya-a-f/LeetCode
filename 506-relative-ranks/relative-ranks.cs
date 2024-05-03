public class Solution
{
    public string[] FindRelativeRanks(int[] score)
    {
        var place = Enumerable.Range(1, score.Length).ToArray();
        var ranks = Array.ConvertAll(place, GetRank);
        Array.Sort(score, place);
        Array.Reverse(place);
        Array.Sort(place, ranks);
        return ranks;
    }

    public string GetRank(int i) => i switch
    {
        1 => "Gold Medal",
        2 => "Silver Medal",
        3 => "Bronze Medal",
        var x => x.ToString(),
    };
}