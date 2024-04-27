public class Solution
{
    public int CountGoodSubstrings(string s) =>
        s.Zip(s.Skip(1), s.Skip(2)).Count(t =>
            t.First  != t.Second &&
            t.Second != t.Third &&
            t.Third  != t.First);
}