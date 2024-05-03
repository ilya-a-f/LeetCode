public class Solution
{
    public string[] FindRelativeRanks(int[] score) => score
        .Select((score, i) => (score, i))
        .OrderByDescending(s => s.score)
        .Select((s, place) => (s.i, rank: GetRank(place + 1)))
        .OrderBy(s => s.i)
        .Select(s => s.rank)
        .ToArray();

    public string GetRank(int i) => i switch
    {
        1 => "Gold Medal",
        2 => "Silver Medal",
        3 => "Bronze Medal",
        var x => x.ToString(),
    };
}