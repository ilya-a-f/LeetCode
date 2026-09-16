public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var n = s.Length;
        Span<int> freq = stackalloc int['z' - 'a' + 1];
        Span<int> freqOfFreq = stackalloc int[n + 1];
        Span<int> freqOfFreqEpoch = stackalloc int[n + 1]; // lazy-reset tag: avoids O(n) full clear every outer iteration

        for (var i = 0; i < n; i++)
        {
            var min = 0;
            var max = 0;
            freq.Clear(); // O(26), already cheap - unchanged

            for (var j = i; j < n; j++)
            {
                var c = s[j] - 'a';
                var prevF = freq[c];
                var currF = ++freq[c];

                // Treat a slot as 0 if it wasn't touched during this i-th pass, instead of physically resetting the whole array
                var prevCount = freqOfFreqEpoch[prevF] == i ? freqOfFreq[prevF] : 0;
                freqOfFreq[prevF] = prevCount - 1;
                freqOfFreqEpoch[prevF] = i; // stamp with current outer-loop generation

                var currCount = freqOfFreqEpoch[currF] == i ? freqOfFreq[currF] : 0;
                freqOfFreq[currF] = currCount + 1;
                freqOfFreqEpoch[currF] = i;

                max = Math.Max(max, currF);

                if (currF == 1)
                    min = 1;
                else
                {
                    // Same lazy-read trick applied to the min check
                    var minCount = freqOfFreqEpoch[min] == i ? freqOfFreq[min] : 0;
                    if (minCount == 0)
                        min += 1;
                }

                result += max - min;
            }
        }

        return result;
    }
}