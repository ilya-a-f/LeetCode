using static System.StringSplitOptions;
using static System.Diagnostics.Debug;

public class Codec
{

    public string encode(IList<string> strs)
    {
        var encoded = new StringBuilder();

        foreach (var str in strs)
        {
            Assert(str.Length <= byte.MaxValue);
            encoded.Append((char)str.Length);
            encoded.Append(str);
        }

        return encoded.ToString();
    }

    public IList<string> decode(string s)
    {
        var decoded = new List<string>();

        for (var i = 0; i < s.Length; i++)
        {
            Assert(s[i] <= byte.MaxValue);
            var str = s.Substring(i + 1, s[i]);
            decoded.Add(str);
            i += s[i];
        }

        return decoded;
    }
}