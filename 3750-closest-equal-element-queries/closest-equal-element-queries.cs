public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var left = Distances(nums, +1);
        var right = Distances(nums, -1);
        var answer = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            var leftDistance = left[queries[i]];
            var rightDistance = right[queries[i]];
            var distance = Math.Min(leftDistance, rightDistance);
            answer[i] = distance == nums.Length ? -1 : distance;
        }

        return answer;

        static int[] Distances(int[] nums, int step)
        {
            var index = 0;
            var n = nums.Length;
            var distances = new int[n];
            Array.Fill(distances, nums.Length);
            var dict = new Dictionary<int, int>();

            for (var i = 0; i < 2 * n; i++)
            {
                var num = nums[index];

                if (dict.TryGetValue(num, out var prev))
                    distances[index] = i - prev;

                index += nums.Length + step;
                index %= nums.Length;
                dict[num] = i;
            }

            return distances;
        }
    }
}