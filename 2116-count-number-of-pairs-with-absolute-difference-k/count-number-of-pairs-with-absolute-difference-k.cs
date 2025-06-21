public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var result = 0;
        Span<int> d = stackalloc int[302];

        foreach (var num in nums)
        {
            result += d[num - k + 100];
            result += d[num + k + 100];
            d[num + 100]  = d[num + 100] + 1;
        }

        return result;
    }
}