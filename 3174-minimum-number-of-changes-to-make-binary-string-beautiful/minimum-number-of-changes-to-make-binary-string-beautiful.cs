public class Solution
{
    public int MinChanges(string s) =>
        s.Chunk(2).Count(c => c[0] != c[1]);
}