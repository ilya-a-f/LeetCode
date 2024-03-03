public class Solution
{
    public int SimilarPairs(string[] words) => words
        .GroupBy(w => w.Aggregate(0, (acc, c) => acc |= 1 << c))
        .Sum(g => g.Count() * (g.Count() - 1) / 2);
}