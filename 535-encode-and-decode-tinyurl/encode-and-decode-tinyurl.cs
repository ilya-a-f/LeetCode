public class Codec
{
    const string alphabet = "01234567890abcdefghijklmnopqrstuvwxyz";
    const string prefix = "http://tinyurl.com/";
    const int retry = 10;
    static int size = 6;

    static readonly Dictionary<string, string> database = new();

    static Codec()
    {
        Console.WriteLine(size);
    }

    public static string GenerateId()
    {
        var maxRandom = (int)Math.Pow(alphabet.Length, size);
        var n = Random.Shared.Next(maxRandom);
        Span<char> buffer = stackalloc char[size];

        for (var i = 0; i < buffer.Length; i++)
        {
            var index = n % alphabet.Length;
            buffer[i] = alphabet[index];
            n /= alphabet.Length;
        }

        return new string(buffer);
    }

    public string encode(string longUrl)
    {
        var maxRetries = Math.Max(retry, database.Count / 1000);

        for (var i = 0; i < maxRetries; i++)
        {
            var id = GenerateId();
            if (database.TryAdd(id, longUrl))
                return prefix + id;
        }

        throw new Exception("Could not generate unique Id");
    }

    public string decode(string shortUrl)
    {
        var i = shortUrl.LastIndexOf('/');
        var id = shortUrl.Substring(i + 1);
        if (database.TryGetValue(id, out var longUrl))
            return longUrl;

        throw new Exception("Could not find Url in database");
    }
}