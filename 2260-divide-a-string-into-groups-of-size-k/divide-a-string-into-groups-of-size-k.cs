public class Solution
{
    public string[] DivideString(string s, int k, char fill) => s
        .Concat(
            Enumerable.Repeat(fill, (k - s.Length % k) % k))
        .Chunk(k)
        .Select(c => new string(c))
        .ToArray();
}