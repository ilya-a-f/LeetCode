public class Solution
{
    public int[] SmallerNumbersThanCurrent(int[] nums) 
    {
        var freq = new Dictionary<int, int>();

        var _ = nums
            .OrderBy(num => num)
            .Aggregate(0, (acc, num) =>
                freq.ContainsKey(num) ? acc + 1 : (freq[num] = acc) + 1);

        return nums.Select(num => freq[num]).ToArray();
    }
}