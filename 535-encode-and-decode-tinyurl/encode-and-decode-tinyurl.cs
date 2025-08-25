public class Codec
{
    const string alphabet = "01234567890abcdefghijklmnopqrstuvwxyz";
    const string prefix = "http://tinyurl.com/";
    const int retry_count = 10;
    const int size = 6;

    static readonly Dictionary<string, string> database = new();

    public static string GenerateId()
    {
        var n = Random.Shared.Next(int.MaxValue);
        Span<char> buffer = stackalloc char[size];

        for (var i = 0; i < buffer.Length; i++)
        {
            var index = n % alphabet.Length;
            buffer[i] = alphabet[index];
            n /= alphabet.Length;
        }

        return new string(buffer);
    }

    // Encodes a URL to a shortened URL
    public string encode(string longUrl)
    {
        for (var i = 0; i < retry_count; i++)
        {
            var id = GenerateId();
            if (database.TryAdd(id, longUrl))
                return prefix + id;
        }

        throw new Exception("Could not generate unique id");
    }

    public string decode(string shortUrl)
    {
        var i = shortUrl.LastIndexOf('/');
        var id = shortUrl.Substring(i + 1);
        if (database.TryGetValue(id, out var longUrl))
            return longUrl;

        throw new Exception("Url not found in database");
    }
}