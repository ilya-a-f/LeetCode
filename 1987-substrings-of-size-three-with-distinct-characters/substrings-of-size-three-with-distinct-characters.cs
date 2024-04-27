public class Solution
{
    public int CountGoodSubstrings(string s) =>
        s.Zip(s.Skip(1), s.Skip(2)).Count(t =>
            t.Item1 != t.Item2 && t.Item2 != t.Item3 && t.Item1 != t.Item3);
}