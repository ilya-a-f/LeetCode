public class Solution
{
    Dictionary<int, int> dict = new();

    public int CountKDifference(int[] nums, int k) =>
        nums.Aggregate(0, (agg, num) =>
        {
            dict[num] = dict.GetValueOrDefault(num) + 1;
            return agg +
                dict.GetValueOrDefault(num - k) +
                dict.GetValueOrDefault(num + k);
        });
}