using static System.Diagnostics.Debug;

public class Codec
{
    public string encode(IList<string> strs)
    {
        var encoded = new StringBuilder();

        foreach (var str in strs)
        {
            for (var i = 0; i < str.Length;)
            {
                var len = Math.Min(byte.MaxValue, str.Length - i);
                ReadOnlySpan<char> span = str.AsSpan(i, len);
                encoded.Append((char)len);
                encoded.Append(span);
                i += len;
            }

            encoded.Append('\0');
        }

        return encoded.ToString();
    }

    public IList<string> decode(string s)
    {
        var decoded = new List<string>();

        for (var i = 0; i < s.Length; i++)
        {
            var buffer = new StringBuilder();

            while (s[i] != '\0')
            {
                ReadOnlySpan<char> span = s.AsSpan(i + 1, s[i]);
                buffer.Append(span);
                i += s[i] + 1;
            }

            decoded.Add(buffer.ToString());
        }

        return decoded;
    }
}