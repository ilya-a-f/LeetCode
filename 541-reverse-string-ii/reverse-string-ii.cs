public class Solution
{
    public string ReverseStr(string s, int k) =>
        string.Concat(s.Chunk(k)
            .SelectMany((c, i) => int.IsEvenInteger(i) ? c.Reverse() : c));
}