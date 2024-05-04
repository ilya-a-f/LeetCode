public class Solution
{
    public string OddString(string[] words) => words
        .GroupBy(w => string.Concat(w.Skip(1).Zip(w, (a, b) => (char)('a' + b - a))))
        .First(gr => gr.Count() == 1)
        .First();
}