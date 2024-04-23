public class Solution
{
    public string ModifyString(string s)
    {
        var prev = 'a';
        var buffer = s.ToCharArray();

        for (var i = 0; i < buffer.Length; i++)
        {            
            if (buffer[i] == '?')
            {                
                buffer[i] = NextChar(prev);
                if (buffer[i] == buffer.ElementAtOrDefault(i + 1))
                    buffer[i] = NextChar(buffer[i]);
            }

            prev = buffer[i];
        }

        return new string(buffer);

        char NextChar(char c) => (char)((c - 'a' + 1) % ('z' - 'a' + 1) + 'a');
    }
}