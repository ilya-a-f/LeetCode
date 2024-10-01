public class Solution
{
    public int TwoSumLessThanK(Span<int> nums, int k)
    {
        var set = new SortedSet<int>();
        set.Add(int.MinValue);
        var result = -1;

        foreach (var num in nums)
        {
            if (num < k - 1)
            {
                var view = set.GetViewBetween(int.MinValue, k - num - 1);
                result = Math.Max(result, num + view.Max);
                set.Add(num);
            }
        }

        return result;
    }
}