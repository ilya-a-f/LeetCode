public class Solution
{
    static HashSet<char>[] rows =
    [
        new("qwertyuiop"),
        new("asdfghjkl"),
        new("zxcvbnm"),
    ];

    public string[] FindWords(string[] words) =>
    (
        from word in words
        let letters = word.ToLower().ToHashSet()
        from row in rows
        where letters.IsSubsetOf(row)
        select word
    ).ToArray();
}