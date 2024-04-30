public class Solution
{
    public string RemoveOuterParentheses(string s)
    {
        var balance = 0;
        var result = new StringBuilder(s.Length);

        foreach (var c in s)
            if (c is '(' && balance++ != 0 ||
                c is ')' && --balance != 0)
                result.Append(c);

        return result.ToString();
    }
}