public class Solution
{
    public IList<IList<int>> FindMissingRanges(int[] nums, int lower, int upper)
    {
        var prev = lower - 1;
        var result =
            from curr in nums.Append(upper + 1)
            let a = prev + 1
            let b = curr - 1
            let _ = prev = curr
            where a <= b
            select new[] { a, b };

        return result.ToList<IList<int>>();
    }
}