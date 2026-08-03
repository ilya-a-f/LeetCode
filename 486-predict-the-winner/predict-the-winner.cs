public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var cache = new Dictionary<(int, int), int>();
        return ScoreDelta(0, nums.Length) >= 0;

        int ScoreDelta(int left, int right)
        {
            if (left == right)
                return 0;

            if (cache.TryGetValue((left, right), out var delta))
                return delta;

            var delta1 = -ScoreDelta(left + 1, right) + nums[left];
            var delta2 = -ScoreDelta(left, right - 1) + nums[right - 1];
            return cache[(left, right)] = Math.Max(delta1, delta2);
        }
    }
}