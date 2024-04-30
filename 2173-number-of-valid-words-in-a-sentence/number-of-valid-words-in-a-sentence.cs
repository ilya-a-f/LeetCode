using System.Text.RegularExpressions;
using static System.Text.RegularExpressions.Regex;
using static System.Text.RegularExpressions.RegexOptions;

public class Solution
{
    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Count(word => Rule1.IsMatch(word) && Rule2(word) && Rule3(word));

    static Regex Rule1 { get; } = new Regex(@"^\D*$", Compiled);

    bool Rule2(string word) => IsMatch(word, @"^[^-]*$|^[^-]*\w-\w[^-]*$", Compiled);

    bool Rule3(string word) => IsMatch(word, @"^[^!.,]*.$", Compiled);
}