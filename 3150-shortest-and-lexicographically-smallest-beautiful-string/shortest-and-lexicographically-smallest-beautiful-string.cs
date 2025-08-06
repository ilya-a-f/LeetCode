public class Solution
{
    public string ShortestBeautifulSubstring(string s, int k)
    {
        var foundBeatifulSubstring = false;
        ReadOnlySpan<char> result = s.AsSpan();
        int beg = 0, end = 0, sum = 0;

        while (beg < s.Length)
        {
            while (sum < k && end < s.Length && end - beg < result.Length)
                sum += s[end++] - '0';
            
            if (sum == k)
            {
                foundBeatifulSubstring = true;
                var sub = s.AsSpan(beg..end);
                if (sub.Length < result.Length ||
                    sub.Length == result.Length &&
                    sub.CompareTo(result, StringComparison.Ordinal) < 0)
                    result = sub;
            }

            sum -= s[beg++] - '0';
        }

        return foundBeatifulSubstring ? new string(result) : string.Empty;
    }
}