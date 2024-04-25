public class Solution
{
    public string ReverseStr(string s, int k) =>
        string.Concat(s.Chunk(k).SelectMany((c, i) => i % 2 == 0 ? c.Reverse() : c));
}