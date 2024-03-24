public class Solution
{
    public string[] FindWords(string[] words) =>
    (
        from word in words
        let hash = Hash(word)
        where rows.Any(row => (hash & ~row) == 0)
        select word
    ).ToArray();

    public static int[] rows =
    [
        Hash("qwertyuiop"), Hash("asdfghjkl"), Hash("zxcvbnm")
    ];

    public static int Hash(string s) => s.ToLower().Aggregate(0, (a, c) => a | 1 << c);
}