public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        Span<int> freq = stackalloc int[101];
        foreach (var num in nums)
            freq[num] += 1;
        
        return TakeSum(freq, 100, 0) -
               TakeSum(freq, 0, 100);

        int TakeSum(Span<int> freq, int start, int end)
        {
            var sum = 0;
            var take = k;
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