public class Solution
{
    public bool MakeEqual(string[] words) => words
        .SelectMany(w => w)
        .GroupBy(c => c)
        .All(g => g.Count() % words.Length == 0);
}