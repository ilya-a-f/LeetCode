public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var mask = ~Chars(allowed);
        return words.Count(word => (Chars(word) & mask) == 0);
        int Chars(string s) => s.Aggregate(0, (a, c) => a | 1 << c);
    }
}