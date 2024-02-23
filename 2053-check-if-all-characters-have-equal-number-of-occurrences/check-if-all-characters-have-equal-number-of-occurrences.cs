public class Solution
{
    public bool AreOccurrencesEqual(string s) => s
        .GroupBy(c => c)
        .GroupBy(g => g.Count())
        .Count() == 1;
}