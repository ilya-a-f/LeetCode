public class Solution
{
    public IList<int> PancakeSort(int[] arr)
    {
        var span = arr.AsSpan();
        var result = new List<int>();

        for (; !span.IsEmpty; span = span[..^1])
        {
            // already in place
            if (span[^1] == span.Length)
                continue;

            // bring to front
            if (span[0] != span.Length)
            {
                var k = span.IndexOf(span.Length) + 1;
                span[..k].Reverse();
                result.Add(k);
            }

            // send to back
            result.Add(span.Length);
            span.Reverse();
        }

        return result;
    }
}