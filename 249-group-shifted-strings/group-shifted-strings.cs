public class Solution
{
    public IList<IList<string>> GroupStrings(string[] strings)
    {
        var result = new List<IList<string>>();
        var dict = new Dictionary<string, int>();

        foreach (var str in strings)
        {
            var norm = Normalize(str);

            if (!dict.TryGetValue(norm, out var index))
                dict[norm] = index = result.Count;

            if (index == result.Count)
                result.Insert(index, []);

            result[index].Add(str);
        }

        return result;

        string Normalize(string s)
        {
            Span<char> buffer = stackalloc char[s.Length];
            s.AsSpan().CopyTo(buffer);
            var shift = 'a' - s[0];

            for (var i = 0; i < s.Length; i++)
            {
                var shifted = buffer[i] - 'a' + shift + 26;
                buffer[i] = (char)(shifted % 26 + 'a');
            }

            return new string(buffer);
        }
    }
}