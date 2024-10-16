public class Solution
{
    public int[] FindXSum(int[] nums, int k, int x)
    {
        var n = nums.Length - k + 1;
        var result = new int[n];

        for (var i = 0; i < n; i++)
            result[i] = XSum(new ArraySegment<int>(nums, i, k));

        return result;

        int XSum(ArraySegment<int> arr) => arr
            .GroupBy(a => a)
            .OrderByDescending(gr => gr.Count())
            .ThenByDescending(gr => gr.Key)
            .Take(x)
            .Sum(gr => gr.Key * gr.Count());
    }
}