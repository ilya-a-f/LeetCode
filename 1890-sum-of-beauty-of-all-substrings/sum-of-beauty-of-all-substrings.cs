public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var freq = new int['z' - 'a' + 1];
        var freqOfFreq = new int[s.Length + 1];

        for (var i = 0; i < s.Length; i++)
        {
            var max = 0;
            var min = 0;
            Array.Clear(freq);
            Array.Clear(freqOfFreq);

            for (var j = i; j < s.Length; j++)
            {
                ref var f = ref freq[s[j] - 'a'];
                freqOfFreq[f] -= 1;
                f += 1;
                freqOfFreq[f] += 1;
                max = Math.Max(max, f);

                if (f == 1)
                    min = 1;
                else if (freqOfFreq[min] == 0)
                    min += 1;

                result += max - min;
            }
        }

        return result;
    }
}