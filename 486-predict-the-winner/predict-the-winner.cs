public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var total = nums.Sum();
        var cache = new Dictionary<(int, int), int>();
        var score = MaxScore(0, nums.Length, total);
        return score * 2 >= total;

        int MaxScore(int left, int right, int rest)
        {
            if (left == right)
                return 0;

            if (cache.TryGetValue((left, right), out var maxScore))
                return maxScore;

            var maxScore1 = MaxScore(left + 1, right, rest - nums[left]);
            var maxScore2 = MaxScore(left, right - 1, rest - nums[right - 1]);
            maxScore = Math.Max(rest - maxScore1, rest - maxScore2);
            return cache[(left, right)] = maxScore;
        }
    }
}