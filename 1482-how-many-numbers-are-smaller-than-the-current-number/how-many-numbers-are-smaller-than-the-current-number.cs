public class Solution
{
    public int[] SmallerNumbersThanCurrent(int[] nums)
    {
        var freq = new Dictionary<int, int>();

        var _ = nums
            .GroupBy(num => num)
            .OrderBy(gr => gr.Key)
            .Aggregate(0, (acc, gr) =>
                (freq[gr.Key] = acc) + gr.Count());

        return nums.Select(num => freq[num]).ToArray();
    }
}