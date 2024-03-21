public class Solution
{
    public int MinimumPushes(string word) => int.DivRem(word.Length, 8) switch
    {
        (var div, var rem) => 4 * div * (div + 1) + (div + 1) * (word.Length % 8),
    };
}