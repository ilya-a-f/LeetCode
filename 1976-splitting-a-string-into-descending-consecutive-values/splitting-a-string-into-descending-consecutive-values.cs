public class Solution
{
    public bool SplitString(string s)
    {
        var span = s.AsSpan();

        for (var i = 1; i < s.Length; i++)
        {
            if (!long.TryParse(span[..i], out var value))
                return false;

            if (TrySplit(span[i..], value))
                return true;
        }

        return false;

        bool TrySplit(ReadOnlySpan<char> span, long value)
        {
            if (span.IsEmpty)
                return true;
            
            for (var i = 1; i <= span.Length; i++)
            {
                if (!long.TryParse(span[..i], out var next))
                    return false;

                if (next >= value)
                    return false;

                if (next == value - 1 && TrySplit(span[i..], next))
                    return true;
            }

            return false;
        }
    }
}