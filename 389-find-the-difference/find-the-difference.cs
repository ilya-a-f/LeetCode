public class Solution
{
    public char FindTheDifference(string s, string t) =>
        (char)t.Concat(s).Aggregate(0, (xor, c) => xor ^ c);
}