public class Solution
{
    public int MaxSameLengthRuns(string s)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var len in EnumerateRunLengths(s))
        {
            freq[len] = freq.GetValueOrDefault(len) + 1;
            result = Math.Max(freq[len], result);
        }

        return result;
    }

    IEnumerable<int> EnumerateRunLengths(string s)
    {
        var length = 1;

        for (var i = 1; i < s.Length; i++)
        {
            if (s[i] != s[i - 1])
            {
                yield return length;
                length = 1;
            }
            else
                length += 1;
        }

        yield return length;
    }
}