public class Codec
{
    const string alphabet = "01234567890abcdefghijklmnopqrstuvwxyx";
    const string prefix = "http://tinyurl.com/";
    const int size = 6;

    static readonly Dictionary<string, string> database = new();

    // Encodes a URL to a shortened URL
    public string encode(string longUrl)
    {
        var n = Random.Shared.Next(int.MaxValue);
        Span<char> buffer = stackalloc char[size];

        for (var i = 0; i < buffer.Length; i++)
        {
            var index = n % alphabet.Length;
            buffer[i] = alphabet[index];
            n /= alphabet.Length;
        }

        var id = new string(buffer);
        database[id] = longUrl;
        return prefix + id;
    }

    public string decode(string shortUrl)
    {
        var i = shortUrl.LastIndexOf('/');
        var id = shortUrl[(i + 1)..];
        return database[id];
    }
}