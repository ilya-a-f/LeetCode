public class Solution
{
    public IList<string> StringSequence(string target)
    {
        var buf = new StringBuilder();
        var result = new List<string>();

        for (var i = 0; i < target.Length; i++)
        for (char c = 'a'; c <= target[i]; c++)
        {
            if (buf.Length == i)
                buf.Append('$');

            buf[^1] = c;
            result.Add(buf.ToString());
        }

        return result;
    }
}