public class Solution
{
    public string ModifyString(string s)
    {
        var chr = 'a';
        var buffer = s.ToCharArray();

        for (var i = 0; i < buffer.Length; i++)
        {
            if (buffer[i] == '?')
            {
                if ((chr = NextChar(chr)) == buffer.ElementAtOrDefault(i + 1))
                    chr = NextChar(chr);
                
                buffer[i] = chr;
            }

            chr = buffer[i];
        }

        return new string(buffer);

        char NextChar(char c) => (char)((c - 'a' + 1) % ('z' - 'a' + 1) + 'a');
    }
}