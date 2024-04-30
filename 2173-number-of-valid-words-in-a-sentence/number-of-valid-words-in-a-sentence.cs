using static System.Text.RegularExpressions.Regex;
using static System.Text.RegularExpressions.RegexOptions;

public class Solution
{
    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Count(word => Rule1(word) && Rule2(word) && Rule3(word));

    bool Rule1(string word) => IsMatch(word, @"^\D*$", Compiled);

    bool Rule2(string word) => IsMatch(word, @"^[^-]*$|^[^-]*\w-\w[^-]*$", Compiled);

    bool Rule3(string word) => IsMatch(word, @"^[^!.,]*.$", Compiled);
}