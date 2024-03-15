public class Solution
{
    public char FindTheDifference(string s, string t) =>
        (char)(t.Sum(c => c) - s.Sum(c => c));
}