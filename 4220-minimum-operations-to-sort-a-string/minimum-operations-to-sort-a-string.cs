public class Solution
{
    public int MinOperations(ReadOnlySpan<char> s)
    {
        if (IsSorted(s))
            return 0;

        if (s.Length == 2)
            return -1;

        var min = Min(s);
        var max = Max(s);

        if (s[0] == min || max == s[^1])
            return 1;

        if (s[0] == max && s[1..].Count(max) == 0 &&
            s[^1] == min && s[..^1].Count(min) == 0)
            return 3;

        return 2;

        static char Min(ReadOnlySpan<char> s)
        {
            ushort min = s[0];

            foreach (var c in s)
                min = Math.Min(c, min);
            
            return (char)min;
        }

        static char Max(ReadOnlySpan<char> s)
        {
            ushort max = s[0];

            foreach (var c in s)
                max = Math.Max(c, max);
            
            return (char)max;
        }

        static bool IsSorted(ReadOnlySpan<char> s)
        {
            for (var i = 1; i < s.Length; i++)
            {
                if (s[i] < s[i - 1])
                    return false;
            }

            return true;
        }
    }
}