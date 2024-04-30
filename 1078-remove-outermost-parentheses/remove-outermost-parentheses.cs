public class Solution
{
    public string RemoveOuterParentheses(string s, int depth = 0) =>
        string.Concat(s.Where(c => c is '(' && depth++ != 0 || c is ')' && --depth != 0));
}