public class Solution
{
    public string RemoveOuterParentheses(string s, int depth = 0) =>
        string.Concat(s.Where(c => c == '(' && depth++ != 0 || c == ')' && --depth != 0));
}