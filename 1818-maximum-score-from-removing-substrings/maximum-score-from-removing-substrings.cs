using System.Runtime.InteropServices;

public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var chars = s.ToList();

        return (x > y) ?
            Remove(chars, "ab") * x + Remove(chars, "ba") * y :
            Remove(chars, "ba") * y + Remove(chars, "ab") * x ;
    }

    private int Remove(List<char> chars, string pattern)
    {
        var copied = 0;

        for (var i = 0; i < chars.Count; i++)
        {
            chars[copied++] = chars[i];

            if (copied >= 2 &&
                pattern[0] == chars[copied - 2] &&
                pattern[1] == chars[copied - 1])
                copied -= 2;
        }

        var removed = (chars.Count - copied) / 2;
        CollectionsMarshal.SetCount(chars, copied);
        return removed;
    }
}