public class Solution
{
    public string RemoveOuterParentheses(string s)
    {
        var result = new StringBuilder();
        var depth = 0;
        var start = 0;

        for (var end = 0; end < s.Length; end++)
        {
            depth += s[end] == '(' ? 1 : -1;

            if (depth == 0)
            {
                var span = s.AsSpan((start + 1)..end);
                result.Append(span);
                start = end + 1;
            }
        }

        return result.ToString();
    }
}