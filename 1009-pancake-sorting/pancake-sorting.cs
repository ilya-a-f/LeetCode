public class Solution
{
    public IList<int> PancakeSort(int[] arr)
    {
        var result = new List<int>();

        for (var span = arr.AsSpan(); !span.IsEmpty; span = span[..^1])
        {
            if (span[^1] != span.Length)
            {
                var index = span.IndexOf(span.Length) + 1;
                span[..index].Reverse();
                span.Reverse();
                result.Add(index);
                result.Add(span.Length);
            }
        }

        return result;
    }
}