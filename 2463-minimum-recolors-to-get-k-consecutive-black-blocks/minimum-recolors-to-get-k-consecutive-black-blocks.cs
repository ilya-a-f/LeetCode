public class Solution
{
    public int MinimumRecolors(string blocks, int k) =>
        Enumerable.Range(0, blocks.Length - k + 1)
            .Min(i => blocks.AsSpan(i..(i+k)).Count('W'));
}