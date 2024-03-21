public class Solution
{
    public int MinimumPushes(string word) => int.DivRem(word.Length, 8) switch
    {
        (var div, var rem) => ((word.Length / 8) + 1) * (4 * (word.Length / 8)  +  (word.Length % 8)),
    };
}