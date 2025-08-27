public class Solution
{
    public string StringHash(string s, int k) =>
        string.Concat(s.Chunk(k).Select(h => (char)(h.Sum(c => c - 'a') % 26 + 'a')));
}