public class Solution
{
    public string LargestMerge(string word1, string word2)
    {
        var n = word1.Length + word2.Length;

        return String.Create(n, (word1, word2), static (result, words) =>
        {
            var span1 = words.Item1.AsSpan();
            var span2 = words.Item2.AsSpan();

            for (var i = 0; i < result.Length; i++)
            {
                if (span1.SequenceCompareTo(span2) > 0)
                {
                    result[i] = span1[0];
                    span1 = span1.Slice(1);
                }
                else
                {
                    result[i] = span2[0];
                    span2 = span2.Slice(1);
                }
            }
        });
    }
}