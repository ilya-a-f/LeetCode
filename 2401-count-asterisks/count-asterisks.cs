public class Solution
{
    public int CountAsterisks(string s) => s
        .Split('|')
        .Where((_, n) => n % 2 == 0)
        .Sum(p => p.Count(c => c == '*'));
}