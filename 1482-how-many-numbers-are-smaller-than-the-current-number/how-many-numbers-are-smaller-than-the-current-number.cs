public class Solution
{
    public int[] SmallerNumbersThanCurrent(int[] nums)
    {
        var sum = 0;
        var freq = nums
            .GroupBy(num => num)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g =>
            {
                var tmp = sum;
                sum += g.Count();
                return tmp;
            });

        return nums.Select(num => freq[num]).ToArray();
    }
}