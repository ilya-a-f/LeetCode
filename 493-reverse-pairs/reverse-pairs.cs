public class Solution
{
    public int ReversePairs(int[] nums)
    {
        var result = 0;
        MergeSort(nums, ref result);
        Console.WriteLine(string.Join(",", nums));
        return result;

        static void MergeSort(Span<int> span, ref int result)
        {
            var n = span.Length;
            if (n <= 1)
                return;
            
            var mid = n / 2;
            var left = span[..mid];
            var right = span[mid..];
            MergeSort(left, ref result);
            MergeSort(right, ref result);
            result += CountReversePairs(left, right);

            var i = 0;
            var j = 0;
            var index = 0;
            var buffer = new int[span.Length];

            while (index < buffer.Length)
            {
                if (i < left.Length && (
                        j == right.Length ||
                        left[i] <= right[j]))
                    buffer[index++] = left[i++];
                else
                    buffer[index++] = right[j++];
            }

            buffer.CopyTo(span);
        }

        static int CountReversePairs(Span<int> left, Span<int> right)
        {
            if (left.Length == 0 || right.Length == 0)
                return 0;

            var i = 0;
            var count = 0;
            
            for (var j = 0; j < right.Length; j++)
            {
                while (i < left.Length && left[i] <= 2L * right[j])
                    i++;
                
                count += left.Length - i;
            }

            return count;
        }
    }
}