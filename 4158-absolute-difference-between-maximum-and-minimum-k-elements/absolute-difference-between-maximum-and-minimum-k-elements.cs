public class Solution
{
    private const int Min = 1;
    private const int Max = 100;

    public int AbsDifference(int[] nums, int k)
    {
        Span<int> freq = stackalloc int[Max + 1];
        k = Math.Min(nums.Length - k, k);

        foreach (var num in nums)
            freq[num]++;

        return TakeSum(freq, Max..Min) -
               TakeSum(freq, Min..Max);

        int TakeSum(Span<int> freq, Range range)
        {
            var sum = 0;
            var take = k;
            var end = range.End.Value;
            var start = range.Start.Value;
            var delta = Math.Sign(end - start);

            for (var i = start; take > 0; i += delta)
            {
                var count = Math.Min(take, freq[i]);
                sum += count * i;
                take -= count;
            }

            return sum;
        }
    }
}