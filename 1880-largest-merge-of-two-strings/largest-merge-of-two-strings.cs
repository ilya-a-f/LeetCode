public class Solution
{
    public string LargestMerge(string word1, string word2)
    {
        var n1 = word1.Length;
        var n2 = word2.Length;
        var n = n1 + n2;

        // Precompute LCP (longest common prefix) table in O(n1*n2) time so that every
        // suffix comparison during the merge becomes O(1) instead of rescanning characters,
        // which in the worst case (e.g. long shared substrings) costs O((n1+n2)^2).
        var lcp = new int[n1 + 1, n2 + 1];
        for (var i = n1 - 1; i >= 0; i--)
        {
            for (var j = n2 - 1; j >= 0; j--)
            {
                lcp[i, j] = word1[i] == word2[j] ? lcp[i + 1, j + 1] + 1 : 0;
            }
        }

        return String.Create(n, (word1, word2, lcp), (buffer, state) =>
        {
            var (w1, w2, lcpTable) = state;
            var i = 0;
            var j = 0;

            for (var k = 0; k < buffer.Length; k++)
            {
                if (i < w1.Length && j < w2.Length)
                {
                    // Jump straight to the first differing character using the LCP table
                    var l = lcpTable[i, j];
                    bool word1Larger;

                    if (i + l == w1.Length)
                        word1Larger = false;              // word1's remainder is a prefix of word2's -> not larger
                    else if (j + l == w2.Length)
                        word1Larger = true;               // word2's remainder exhausted first -> word1 is larger
                    else
                        word1Larger = w1[i + l] > w2[j + l]; // O(1) comparison of the first differing chars

                    if (word1Larger)
                    {
                        buffer[k] = w1[i];
                        i++;
                    }
                    else
                    {
                        buffer[k] = w2[j];
                        j++;
                    }
                }
                else if (i < w1.Length)
                {
                    buffer[k] = w1[i];
                    i++;
                }
                else
                {
                    buffer[k] = w2[j];
                    j++;
                }
            }
        });
    }
}