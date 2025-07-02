using static System.StringSplitOptions;

public class Codec
{

    public string encode(IList<string> strs)
    {
        var s = string.Join('\n', strs.Select(s => string.Join(',', s.Select(c => (int)c))));
        Console.WriteLine(s);
        return s;
    }

    public IList<string> decode(string s) =>
        Array.ConvertAll(s.Split('\n'), s => string.Concat(s.Split(',', RemoveEmptyEntries).Select(c => (char)int.Parse(c))));
}