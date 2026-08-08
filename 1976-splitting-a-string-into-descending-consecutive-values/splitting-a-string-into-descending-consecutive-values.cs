public class Solution
{
    public bool SplitString(string s)
    {
        var span = s.AsSpan();

        for (var i = 1; i < s.Length; i++)
        {
            if (!long.TryParse(span[..i], out var first))
                return false;

            if (TrySplit(span[i..], first))
                return true;
        }

        return false;

        bool TrySplit(ReadOnlySpan<char> span, long prev)
        {
            if (span.IsEmpty)
                return true;
            
            for (var i = 1; i <= span.Length; i++)
            {
                if (!long.TryParse(span[..i], out var curr))
                    return false;

                if (curr >= prev)
                    return false;

                if (curr == prev - 1 && TrySplit(span[i..], curr))
                    return true;
            }

            return false;
        }
    }
}