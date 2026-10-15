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
                var index = span.IndexOf(span.Length) + 1;
                span[..index].Reverse();
                span.Reverse();

                result.Add(index);
                result.Add(span.Length);
            }

            span = span[..^1];
        }

        return result;
    }
}