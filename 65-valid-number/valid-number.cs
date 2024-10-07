using System.Text.RegularExpressions;

public class Solution
{
    static readonly Regex Regex =
        new(@"^[+-]?(\d+|\d+\.|\d+\.\d+|\.\d+)([eE][+-]?\d+)?$",
        RegexOptions.Compiled | RegexOptions.NonBacktracking);

    public bool IsNumber(string s) => Regex.IsMatch(s);
}