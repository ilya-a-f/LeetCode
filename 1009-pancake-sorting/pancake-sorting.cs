public class Solution
{
    public IList<int> PancakeSort(int[] arr)
    {
        var result = new List<int>();
        var span = arr.AsSpan();

        while (!span.IsEmpty)
        {
            var index = span.IndexOf(span.Length) + 1;
            if (index != span.Length)
            {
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