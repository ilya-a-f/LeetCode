public class Solution
{
    string[] rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    public string[] FindWords(string[] words) =>
    (
        from word in words
        from row in rows
        where !word.ToLower().Except(row).Any()
        select word
    ).ToArray();
}