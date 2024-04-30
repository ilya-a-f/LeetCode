public class Solution
{
    public string RemoveOuterParentheses(string s)
    {
        var start = 0;
        var balance = 0;
        var result = new StringBuilder();

        for (var end = 0; end < s.Length; end++)
        {
            balance += s[end] == '(' ? 1 : -1;

            if (balance == 0)
            {
                var span = s.AsSpan((start + 1)..end);
                result.Append(span);
                start = end + 1;
            }
        }

        return result.ToString();
    }
}