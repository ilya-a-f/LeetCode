public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dic = nums
            .GroupBy(num => num)
            .ToDictionary(g => g.Key, g => g.Count());

        return nums.Sum(num =>
            dic.GetValueOrDefault(num - k) +
            dic.GetValueOrDefault(num + k)) / 2;
    }
}