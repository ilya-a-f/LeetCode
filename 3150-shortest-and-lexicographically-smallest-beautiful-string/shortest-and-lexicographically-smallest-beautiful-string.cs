public class Solution
{
    public string ShortestBeautifulSubstring(string s, int k)
    {
        var foundBeatifulSubstring = false;
        ReadOnlySpan<char> result = s.AsSpan();

        for (int beg = 0, end = 0, sum = 0; end < s.Length; end++)
        {
            sum += s[end] - '0';

            for (; sum == k; beg++)
            {
                foundBeatifulSubstring = true;
                var sub = s.AsSpan(beg..(end + 1));
                if (sub.Length < result.Length ||
                    sub.Length == result.Length &&
                    sub.CompareTo(result, StringComparison.Ordinal) < 0)
                    result = sub;

                sum -= s[beg] - '0';
            }
        }

        return foundBeatifulSubstring ? new string(result) : string.Empty;
    }
}