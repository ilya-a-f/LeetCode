public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        Span<int> freq = stackalloc int[101];
        foreach (var num in nums)
            freq[num]++;

        return TakeSum(freq, 100..1) -
               TakeSum(freq, 1..100);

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