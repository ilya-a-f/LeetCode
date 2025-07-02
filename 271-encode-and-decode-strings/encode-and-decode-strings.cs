public class Codec
{
    public string encode(IList<string> strs)
    {
        var encoded = new StringBuilder();

        foreach (var str in strs)
        {
            encoded.Append(str.Length);
            encoded.Append('\n');
            encoded.Append(str);
        }

        return encoded.ToString();
    }

    public IList<string> decode(string s)
    {
        var decoded = new List<string>();

        for (var i = 0; i < s.Length;)
        {
            var len = 0;
            while (s[i] != '\n')
                len = len * 10 + s[i++] - '0';
            
            var str = s.Substring(++i, len);
            decoded.Add(str);
            i += len;
        }

        return decoded;
    }
}