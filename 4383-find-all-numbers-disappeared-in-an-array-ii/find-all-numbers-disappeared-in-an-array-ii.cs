public class Solution
{
    public IList<IList<int>> FindDisappearedNumbers(int[] nums, int lower, int upper)
    {
        var result = new List<IList<int>>();
        var set = nums.ToHashSet();
        var last = lower - 1;

        for (var num = lower; num <= upper; num++)
        {
            if (set.Contains(num))
            {
                TryAdd(last + 1, num - 1);
                last = num;
            }
        }

        TryAdd(last + 1, upper);
        return result;

        void TryAdd(int from, int to)
        {
            if (from <= to)
                result.Add([from, to]);
        }
    }
}