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

        return SumOfKElements(freq, k, Max, -1) -
               SumOfKElements(freq, k, Min, +1);

        int SumOfKElements(Span<int> freq, int k, int i, int step)
        {
            var sum = 0;

            for (; k > 0; i += step)
            {
                var count = Math.Min(k, freq[i]);
                sum += count * i;
                k -= count;
            }

            return sum;
        }
    }
}