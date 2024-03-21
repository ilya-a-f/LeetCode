public class Solution {
    public int MinimumPushes(string word) =>
        int.DivRem(word.Length, 8) switch
        {
            (0, var rem) => rem,
            (1, var rem) => 8 + 2 * rem,
            (2, var rem) => 8 + 8 * 2 + 3 * rem,
            (3, var rem) => 8 + 8 * 2 + 8 * 3 + 4 * rem,
        };
}