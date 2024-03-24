public class Solution
{
    static string[] rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    public string[] FindWords(string[] words) =>
    (
        from word in words
        let letters = word.ToLower().ToHashSet()
        where rows.Any(row => letters.IsSubsetOf(row))
        select word
    ).ToArray();
}