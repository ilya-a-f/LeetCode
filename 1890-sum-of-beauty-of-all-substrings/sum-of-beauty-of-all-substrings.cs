public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        Span<int> freq = stackalloc int['z' - 'a' + 1];
        Span<int> freqOfFreq = stackalloc int[s.Length + 1];

        for (var i = 0; i < s.Length; i++)
        {
            var min = 0;
            var max = 0;
            freq.Clear();

            for (var j = i; j < s.Length; j++)
            {
                freqOfFreq[j - i + 1] = 0;
                var c = s[j] - 'a';
                var prevF = freq[c];
                var currF = ++freq[c];
                freqOfFreq[prevF] -= 1;
                freqOfFreq[currF] += 1;
                max = Math.Max(max, currF);

                if (currF == 1)
                    min = 1;
                else if (freqOfFreq[min] == 0)
                    min += 1;

                result += max - min;
            }
        }

        return result;
    }
}