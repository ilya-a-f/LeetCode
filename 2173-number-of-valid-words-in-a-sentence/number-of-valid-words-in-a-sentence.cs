using System.Text.RegularExpressions;

public class Solution
{
    static Regex[] Rules =
    [
        new Regex(@"^\D*$"),                      // rule 1
        new Regex(@"^[^-]*$|^[^-]*\w-\w[^-]*$"),  // rule 2
        new Regex(@"^[^!.,]*.$"),                 // rule 3
    ];

    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Count(word => Rules.All(rule => rule.IsMatch(word)));
}