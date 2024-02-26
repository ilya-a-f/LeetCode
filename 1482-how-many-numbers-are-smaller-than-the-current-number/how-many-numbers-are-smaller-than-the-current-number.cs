public class Solution
{
    public int[] SmallerNumbersThanCurrent(int[] nums)
    {
        var freq = new Dictionary<int, int>();

        var _ = nums
            .GroupBy(num => num)
            .OrderBy(g => g.Key)
            .Aggregate(0, (acc, g) =>
                (freq[g.Key] = acc) + g.Count());

        return nums.Select(num => freq[num]).ToArray();
    }
}