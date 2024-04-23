public class Solution
{
    public string ModifyString(string s)
    {
        var buffer = s.ToCharArray();

        for (var i = 0; i < buffer.Length; i++)
        {            
            if (buffer[i] == '?')
            {
                buffer[i] = i > 0 ? NextChar(buffer[i - 1]) : 'a';
                if (i < buffer.Length - 1 && buffer[i + 1] == buffer[i])
                    buffer[i] = NextChar(buffer[i]);
            }
        }

        return new string(buffer);

        char NextChar(char c) => (char)((c - 'a' + 1) % ('z' - 'a' + 1) + 'a');
    }
}