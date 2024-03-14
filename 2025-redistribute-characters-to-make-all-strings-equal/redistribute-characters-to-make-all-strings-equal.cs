public class Solution
{
    public bool MakeEqual(string[] words) => words
        .SelectMany(w => w)
        .GroupBy(c => c)
        .All(gr => gr.Count() % words.Length == 0);
}