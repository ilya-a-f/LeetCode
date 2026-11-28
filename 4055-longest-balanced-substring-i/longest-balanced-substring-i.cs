public class Solution
{
    public int LongestBalanced(string s)
    {
        var maxLength = 0;
        Span<int> freq = stackalloc int['z' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            freq.Clear();
            var maxFreq = 0;
            var distinct = 0;

            for (var j = i; j < s.Length; j++)
            {
                var f = ++freq[s[j]];
                if (f == 1) distinct++;

                var length = j - i + 1;
                maxFreq = Math.Max(f, maxFreq);

                if (distinct * maxFreq == length)
                    maxLength = Math.Max(length, maxLength);
            }
        }

        return maxLength;
    }
}