public class Solution
{
    public string RemoveOuterParentheses(ReadOnlySpan<char> s)
    {
        var result = new StringBuilder();
        var depth = 0;

        for (int begin = 0, end = 0; end < s.Length; end++)
        {
            depth += s[end] == '(' ? 1 : -1;

            if (depth == 0)
            {
                result.Append(s[(begin+1)..end]);
                begin = end + 1;
            }
        }

        return result.ToString();
    }
}