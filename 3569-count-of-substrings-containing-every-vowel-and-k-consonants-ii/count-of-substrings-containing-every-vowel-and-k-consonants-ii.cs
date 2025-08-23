public class Solution
{
    public long CountOfSubstrings(string word, int k)
    {
        var result = 0L;
        int beg1 = 0, beg2 = 0;
        Span<int> freq1 = stackalloc int[6];
        Span<int> freq2 = stackalloc int[6];

        for (var end = 0; end < word.Length; end++)
        {
            CounterOf(freq1, word[end]) += 1;
            CounterOf(freq2, word[end]) += 1;

            for (; Valid(freq1, k + 1); beg1++)
                CounterOf(freq1, word[beg1]) -= 1;

            for (; Valid(freq2, k + 0); beg2++)
                CounterOf(freq2, word[beg2]) -= 1;

            result += beg2 - beg1;
        }

        return result;

        ref int CounterOf(Span<int> freq, char c)
        {
            var i = c switch
            {
                'a' => 0,
                'e' => 1,
                'i' => 2,
                'o' => 3,
                'u' => 4,
                  _ => 5,
            };

            return ref freq[i];
        }

        bool Valid(Span<int> freq, int cons) =>
            freq[0] > 0 &&
            freq[1] > 0 &&
            freq[2] > 0 &&
            freq[3] > 0 &&
            freq[4] > 0 &&
            freq[5] >= cons;
    }
}