public class Solution
{
    public bool IsNumber(string s) => Regex.IsMatch(s);

    static readonly System.Text.RegularExpressions.Regex Regex =
        new(@"^[+-]?(\d+|\d+\.|\d+\.\d+|\.\d+)([eE][+-]?\d+)?$");
}