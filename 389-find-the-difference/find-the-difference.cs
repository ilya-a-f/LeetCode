public class Solution
{
    public char FindTheDifference(string s, string t) =>
        t.Concat(s).Aggregate((xor, c) => (char)(xor ^ c));
}