public class Solution
{
    static HashSet<char>[] rows =
    [
        new("qwertyuiop"), new("asdfghjkl"), new("zxcvbnm")
    ];

    public string[] FindWords(string[] words) =>
    (
        from row in rows
        from word in words
        where word.ToLower().ToHashSet().IsSubsetOf(row)
        select word
    ).ToArray();
}