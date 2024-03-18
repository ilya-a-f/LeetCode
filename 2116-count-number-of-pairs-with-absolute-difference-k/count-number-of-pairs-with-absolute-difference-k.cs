public class Solution
{
    Dictionary<int, int> dict = new();

    public int CountKDifference(int[] nums, int k) =>
        nums.Aggregate(0, (agg, num) =>
        {
            dict[num] = dict.GetValueOrDefault(num) + 1;

            if (dict.ContainsKey(num - k))
                agg += dict[num - k];

            if (dict.ContainsKey(num + k))
                agg += dict[num + k];

            return agg;
        });
}