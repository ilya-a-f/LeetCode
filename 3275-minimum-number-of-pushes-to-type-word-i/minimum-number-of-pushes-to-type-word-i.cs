public class Solution
{
    public int MinimumPushes(string word) => int.DivRem(word.Length, 8) switch
    {
        (var div, var rem) => (div + 1) * (4 * div  +  (word.Length % 8)),
    };
}