public class Solution
{
    public string RemoveOuterParentheses(string s)
    {
        var balance = 0;
        var result = new StringBuilder(s.Length);

        foreach (var c in s)
        {
            if (c == '(')
                result.Append(c, int.Sign(balance++));
            
            if (c == ')')
                result.Append(c, int.Sign(--balance));
        }

        return result.ToString();
    }
}