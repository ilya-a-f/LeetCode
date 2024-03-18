public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dic = nums.GroupBy(n => n).ToDictionary(g => g.Key, g => g.Count());
        return nums.Sum(num => dic.GetValueOrDefault(num + k));
    }
}