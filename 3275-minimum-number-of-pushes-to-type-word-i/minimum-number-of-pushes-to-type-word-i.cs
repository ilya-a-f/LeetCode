public class Solution
{
    public int MinimumPushes(string word) =>
        ((word.Length >> 3) + 1) * (((word.Length >> 1) & -4) + (word.Length & 7));
}