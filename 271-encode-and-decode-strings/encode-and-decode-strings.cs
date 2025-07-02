public class Codec
{
    const string NewLine = "\r\n";

    public string encode(IList<string> strs)
    {
        var encoded = new StringBuilder();

        foreach (var str in strs)
        {
            var len = Convert.ToString(str.Length, 16);
            encoded.Append(len);
            encoded.Append(NewLine);
            encoded.Append(str);
            encoded.Append(NewLine);
        }

        return encoded.ToString();
    }

    public IList<string> decode(string s)
    {
        var decoded = new List<string>();

        for (var i = 0; i < s.Length;)
        {
            var len = ParseHex(s, ref i);
            i += NewLine.Length;
            var str = s.Substring(i, len);
            i += len + NewLine.Length;
            decoded.Add(str);
        }

        return decoded;
    }

    public static int ParseHex(string s, ref int i)
    {
        var hex = 0;

        while (i < s.Length && char.IsAsciiHexDigit(s[i]))
        {
            hex = hex * 16 + s[i] switch
            {
                >= '0' and <= '9' => s[i] - '0',
                >= 'a' and <= 'z' => s[i] - 'a' + 10,
                >= 'A' and <= 'Z' => s[i] - 'A' + 10,
            };

            i += 1;
        }

        return hex;
    }
}