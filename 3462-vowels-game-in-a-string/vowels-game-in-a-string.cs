public class Solution
{
    public bool DoesAliceWin(string s) =>
        s.AsSpan().ContainsAny("aeiou");
}