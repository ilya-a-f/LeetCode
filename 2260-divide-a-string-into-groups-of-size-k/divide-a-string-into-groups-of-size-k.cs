public class Solution
{
    public string[] DivideString(string s, int k, char fill) => s
        .Chunk(k)
        .Select(c => new string(c).PadRight(k, fill))
        .ToArray();
}