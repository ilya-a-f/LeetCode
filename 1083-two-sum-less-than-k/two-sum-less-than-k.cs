public class Solution
{
    public int TwoSumLessThanK(Span<int> nums, int k)
    {
        var set = new SortedSet<int>();
        set.Add(int.MinValue);
        set.Add(int.MaxValue);
        var result = -1;

        foreach (var num in nums)
        {
            var view = set.GetViewBetween(int.MinValue, k - num - 1);
            result = Math.Max(num + view.Max, result);
            set.Add(num);
        }

        return result;
    }
}