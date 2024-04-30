using System.Text.RegularExpressions;

public class Solution
{
    static Regex[] Rules =
    [
        new Regex(@"^\D*$"),
        new Regex(@"^[^-]*$|^[^-]*\w-\w[^-]*$"),
        new Regex(@"^[^!.,]*.$"),
    ];

    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Count(word => Rules.All(rule => rule.IsMatch(word)));
}