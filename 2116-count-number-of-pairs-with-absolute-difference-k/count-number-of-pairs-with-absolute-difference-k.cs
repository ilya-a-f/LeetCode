public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dict = nums
            .GroupBy(num => num)
            .ToDictionary(g => g.Key, g => g.Count());

        return nums.Sum(num =>
            dict.GetValueOrDefault(num - k) +
            dict.GetValueOrDefault(num + k)) / 2;
    }
}