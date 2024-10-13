using System.Runtime.InteropServices;

public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var chars = s.ToList();

        return (x > y) switch
        {
            true  => x * Remove(chars, "ab") + y * Remove(chars, "ba"),
            false => y * Remove(chars, "ba") + x * Remove(chars, "ab"),
        };
    }

    private int Remove(List<char> chars, string pattern)
    {
        var count = 0;
        var removed = 0;

        for (var i = 0; i < chars.Count; i++)
        {
            if (chars.ElementAtOrDefault(count - 1) == pattern[0] &&
                chars[i] == pattern[1])
            {
                count -= 1;
                removed += 1;
            }
            else
            {
                chars[count++] = chars[i];
            }
        }

        CollectionsMarshal.SetCount(chars, count);
        return removed;
    }
}