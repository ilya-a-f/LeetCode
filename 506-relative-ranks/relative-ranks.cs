public class Solution
{
    public string[] FindRelativeRanks(int[] score)
    {
        var places = Enumerable.Range(1, score.Length).ToArray();
        var ranks = Array.ConvertAll(places, GetRank);
        Array.Sort(score, places);
        Array.Reverse(places);
        Array.Sort(places, ranks);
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