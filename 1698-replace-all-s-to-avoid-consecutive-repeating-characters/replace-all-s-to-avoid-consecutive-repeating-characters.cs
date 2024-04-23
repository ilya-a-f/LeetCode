public class Solution
{
    public string ModifyString(string s)
    {
        var buffer = s.ToCharArray();

        for (var i = 0; i < buffer.Length; i++)
        {
            if (buffer[i] == '?')
            {
                var prev = GetLetter(i - 1);
                buffer[i] = ShiftLetter(prev);
                if (buffer[i] == GetLetter(i + 1))
                    buffer[i] = ShiftLetter(buffer[i]);
            }
        }

        return new string(buffer);

        char GetLetter(int i) => (i >= 0 && i < buffer.Length) ? buffer[i] : 'a';

        // a -> b, b -> c, ... , z -> a
        char ShiftLetter(char c) => (char)((c - 'a' + 1) % ('z' - 'a' + 1) + 'a');
    }
}