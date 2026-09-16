public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var n = s.Length;
        Span<int> freq = stackalloc int['z' - 'a' + 1];
        Span<int> freqOfFreq = stackalloc int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var minF = 0;
            var maxF = 0;
            freq.Clear();

            for (var j = i; j < n; j++)
            {
                freqOfFreq[j - i + 1] = 0;

                var index = s[j] - 'a';
                ref var f = ref freq[index];

                var prevF = f;
                var currF = ++f;
                maxF = Math.Max(maxF, currF);

                freqOfFreq[prevF] -= 1;
                freqOfFreq[currF] += 1;

                if (currF == 1)
                    minF = 1;
                else if (freqOfFreq[minF] == 0)
                    minF += 1;

                result += maxF - minF;
            }
        }

        return result;
    }
}