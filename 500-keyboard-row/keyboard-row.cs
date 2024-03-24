public class Solution
{
    public string[] FindWords(string[] words) =>
    (
        from word in words
        let letters = word.ToLower().ToHashSet()
        where rows.Any(row => letters.IsSubsetOf(row))
        select word
    ).ToArray();

    private static HashSet<char>[] rows =
    [
        new("qwertyuiop"), new("asdfghjkl"), new("zxcvbnm")
    ];
}