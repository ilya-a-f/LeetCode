using System.Text.RegularExpressions;

public class Solution
{
    static Regex Regex = new(@"^[+-]?(\d+|\d+\.|\d+\.\d+|\.\d+)([eE][+-]?\d+)?$");

    public bool IsNumber(string s) => Regex.IsMatch(s);
}