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
        let letters = word.ToLower().ToHashSet()
        where letters.IsSubsetOf(row)
        select word
    ).ToArray();
}