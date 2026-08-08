public class Solution
{
    public bool SplitString(string s)
    {
        var span = s.AsSpan();

        for (var i = 1; i < span.Length; i++)
        {
            if (!long.TryParse(span[..i], out var first))
                return false;

            if (TrySplit(span[i..], first - 1))
                return true;
        }

        return false;

        bool TrySplit(ReadOnlySpan<char> span, long expect)
        {
            if (span.IsEmpty)
                return true;

            if (expect < 0)
                return false;

            for (var i = 1; i <= span.Length; i++)
            {
                if (!long.TryParse(span[..i], out var curr) || curr > expect)
                    return false;

                if (curr == expect && TrySplit(span[i..], curr - 1))
                    return true;
            }

            return false;
        }
    }
}