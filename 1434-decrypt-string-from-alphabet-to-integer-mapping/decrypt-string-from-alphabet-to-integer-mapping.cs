public class Solution
{
    public string FreqAlphabets(string s)
    {
        var buffer = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if (i + 2 < s.Length && s[i + 2] == '#')
            {
                var num = s.AsSpan(i..(i+2));
                var chr = (char)(int.Parse(num) - 10 + 'j');
                buffer.Append(chr);
                i += 2;
            }
            else
            {
                var num = s.AsSpan(i..(i+1));
                var chr = (char)(int.Parse(num) - 1 + 'a');
                buffer.Append(chr);
            }
        }

        return buffer.ToString();
    }
}