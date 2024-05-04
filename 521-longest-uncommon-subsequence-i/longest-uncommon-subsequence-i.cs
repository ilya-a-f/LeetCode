public class Solution
{
    public int FindLUSlength(string a, string b) =>
        a == b ? -1 : Math.Max(a.Length, b.Length);
}