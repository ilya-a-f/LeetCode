public class Solution
{
    public int MinimumPushes(string word) => 
        (word.Length / 8 + 1) * (4 * (word.Length / 8) + (word.Length & 7));
}