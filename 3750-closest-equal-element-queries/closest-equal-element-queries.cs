public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var dict = new Dictionary<int, List<int>>();
        var answer = new int[queries.Length];

        for (var i = 0; i < nums.Length; i++)
        {
            if (!dict.TryGetValue(nums[i], out var indices))
                dict[nums[i]] = indices = new();
            
            indices.Add(i);
        }

        for (var i = 0; i < queries.Length; i++)
        {
            var index = queries[i];
            var num = nums[index];
            var indices = dict[num];

            if (indices.Count == 1)
            {
                answer[i] = -1;
                continue;
            }

            var curr = indices.BinarySearch(queries[i]);
            var next = indices[(curr + indices.Count + 1) % indices.Count];
            var prev = indices[(curr + indices.Count - 1) % indices.Count];
            var nextDistance = (next - index + nums.Length) % nums.Length;
            var prevDistance = (index - prev + nums.Length) % nums.Length;
            answer[i] = Math.Min(nextDistance, prevDistance);
        }

        return answer;
    }
}