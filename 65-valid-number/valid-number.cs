public class Solution
{
    public bool IsNumber(string s) => regex.IsMatch(s);

    static readonly System.Text.RegularExpressions.Regex regex =
        new(@"^[+-]?(\d+|\d+\.|\.\d+|\d+\.\d+)([eE][+-]?\d+)?$");
}