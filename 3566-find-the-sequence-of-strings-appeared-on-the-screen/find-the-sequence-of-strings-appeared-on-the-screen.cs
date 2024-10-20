public class Solution
{
    public IList<string> StringSequence(string target)
    {
        var buf = new StringBuilder();
        var result = new List<string>();

        for (var i = 0; i < target.Length; i++)
        {
            buf.Append('$');

            for (var j = 'a'; j <= target[i]; j++)
            {
                buf[^1] = j;
                result.Add(buf.ToString());
            }
        }

        return result;
    }
}