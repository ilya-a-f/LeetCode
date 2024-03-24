public class Solution
{
    string[] rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    public string[] FindWords(string[] words) =>
    (
        from row in rows
        from word in words
        where !word.ToLower().Except(row).Any()
        select word
    ).ToArray();
}