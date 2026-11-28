public class Solution
{
    public int LongestBalanced(string s)
    {
        var maxLength = 0;
        const int Size = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[Size];

        for (var i = 0; i < s.Length; i++)
        {
            freq.Clear();
            var maxFreq = 0;
            var distinct = 0;

            for (var j = i; j < s.Length; j++)
            {
                var c = s[j] - 'a';
                var length = j - i + 1;
                ref var f = ref freq[c];

                distinct += f == 0 ? 1 : 0;
                maxFreq = Math.Max(++f, maxFreq);

                if (maxFreq * distinct == length)
                    maxLength = Math.Max(length, maxLength);
            }
        }

        return maxLength;
    }
}