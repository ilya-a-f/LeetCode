public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        Span<int> freq = stackalloc int[101];
        foreach (var num in nums)
            freq[num]++;

        return TakeSum(freq, from: 100, to: 0) -
               TakeSum(freq, from: 0, to: 100);

        int TakeSum(Span<int> freq, int from, int to)
        {
            var sum = 0;
            var take = k;
            var delta = Math.Sign(to - from);

            for (var i = from; take > 0; i += delta)
            {
                var count = Math.Min(take, freq[i]);
                sum += count * i;
                take -= count;
            }

            return sum;
        }
    }
}