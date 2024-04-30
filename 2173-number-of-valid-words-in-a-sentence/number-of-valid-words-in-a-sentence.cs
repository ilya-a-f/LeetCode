using System.Text.RegularExpressions;
using static System.Text.RegularExpressions.Regex;
using static System.Text.RegularExpressions.RegexOptions;

public class Solution
{
    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Count(word => Rule1.IsMatch(word) && Rule2.IsMatch(word) && Rule3.IsMatch(word));

    static Regex Rule1 { get; } = new Regex(@"^\D*$", Compiled);

    static Regex Rule2 { get; } = new Regex(@"^[^-]*$|^[^-]*\w-\w[^-]*$", Compiled);

    static Regex Rule3 { get; } = new Regex(@"^[^!.,]*.$", Compiled);
}