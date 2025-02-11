public class Solution
{
    public string RemoveOccurrences(string s, string part)
    {
        var result = new StringBuilder();

        foreach (var c in s)
        {
            result.Append(c);

            if (EndsWith(result, part))
                result.Length -= part.Length;
        }

        return result.ToString();
    }

    public bool EndsWith(StringBuilder buf, string str)
    {
        var start = buf.Length - str.Length;
        if (start < 0)
            return false;

        for (var i = 0; i < str.Length; i++)
            if (buf[start + i] != str[i])
                return false;

        return true;
    }
}