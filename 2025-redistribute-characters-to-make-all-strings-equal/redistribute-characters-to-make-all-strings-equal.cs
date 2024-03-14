public class Solution
{
    public bool MakeEqual(string[] words) => words
        .SelectMany(w => w)
        .GroupBy(c => c, (_, g) => g.Count())
        .All(n => n % words.Length == 0);
}