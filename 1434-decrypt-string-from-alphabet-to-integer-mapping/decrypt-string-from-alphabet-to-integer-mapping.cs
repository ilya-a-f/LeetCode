public class Solution
{
    public string FreqAlphabets(string s) =>
        string.Concat(Scan(s));

    public IEnumerable<char> Scan(string s)
    {
        for (var i = 0; i < s.Length; i++)
        {
            if (s.ElementAtOrDefault(i + 2) == '#')
            {
                var num = s.AsSpan(i..(i+2));
                var chr = (char)(int.Parse(num) - 10 + 'j');
                yield return chr;
                i += 2;
            }
            else
            {
                var num = s.AsSpan(i..(i+1));
                var chr = (char)(int.Parse(num) - 1 + 'a');
                yield return chr;
            }
        }
    }
}