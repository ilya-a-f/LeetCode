public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var answer = new int[queries.Length];
        var leftDistances = GetDistances(nums, +1);
        var rightDistances = GetDistances(nums, -1);

        for (var i = 0; i < queries.Length; i++)
        {
            var left = leftDistances[queries[i]];
            var right = rightDistances[queries[i]];
            var distance = Math.Min(left, right);

            if (distance != nums.Length)
                answer[i] = distance;
            else
                answer[i] = -1;
        }

        return answer;

        static int[] GetDistances(int[] nums, int step)
        {
            var index = 0;
            var n = nums.Length;
            var distances = new int[n];
            var dict = new Dictionary<int, int>();

            for (var i = 0; i < 2 * n; i++)
            {
                if (dict.TryGetValue(nums[index], out var j))
                    distances[index] = i - j;

                dict[nums[index]] = i;
                index += n + step;
                index %= n;
            }

            return distances;
        }
    }
}