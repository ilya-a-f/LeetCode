public class Solution
{
    public IList<int> PancakeSort(int[] arr)
    {
        var result = new List<int>();
        var span = arr.AsSpan();

        while (!span.IsEmpty)
        {
            if (span[^1] != span.Length)
            {
                if (span[0] != span.Length)
                {
                    // bring to front
                    var index = span.IndexOf(span.Length) + 1;
                    span[..index].Reverse();
                    result.Add(index);
                }

                // send to back
                result.Add(span.Length);
                span.Reverse();
            }

            span = span[..^1];
        }

        return result;
    }
}