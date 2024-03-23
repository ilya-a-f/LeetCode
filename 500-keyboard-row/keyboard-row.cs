public class Solution
{
    string[] rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    public string[] FindWords(string[] words) => words
        .Where(word => rows.Any(row => !word.ToLower().Except(row).Any()))
        .ToArray();
}