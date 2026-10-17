public class Solution
{
    public string LargestMerge(string word1, string word2)
    {
        var span1 = word1.AsSpan();
        var span2 = word2.AsSpan();
        var merge = new StringBuilder();

        while (!span1.IsEmpty && !span2.IsEmpty)
        {
            int res = span1.SequenceCompareTo(span2);

            if (res > 0)
            {
                merge.Append(span1[0]);
                span1 = span1.Slice(1);
            }
            else
            {
                merge.Append(span2[0]);
                span2 = span2.Slice(1);
            }
        }

        merge.Append(span1);
        merge.Append(span2);
        return merge.ToString();
    }
}