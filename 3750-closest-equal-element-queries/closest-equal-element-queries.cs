public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var n = nums.Length;
        var answer = new int[queries.Length];
        var distances = new int[n];
        Array.Fill(distances, -1); // Direct sentinel: unique-value elements stay -1

        // Single forward pass: group each value's occurrence indices (arrive pre-sorted)
        var groups = new Dictionary<int, List<int>>();
        for (var i = 0; i < n; i++)
        {
            if (!groups.TryGetValue(nums[i], out var list))
                groups[nums[i]] = list = new List<int>();
            list.Add(i);
        }

        // One pass over every group: compute min circular gap for each element
        foreach (var indices in groups.Values)
        {
            var k = indices.Count;
            if (k == 1) continue; // Unique value — distance stays -1

            // Seed: left gap for indices[0] is the circular wrap-around from indices[k-1]
            var prevGap = n - indices[k - 1] + indices[0];
            for (var i = 0; i < k; i++)
            {
                // Right gap to next occurrence; at last element wrap around via n + indices[0]
                var fwdGap = (i < k - 1 ? indices[i + 1] : n + indices[0]) - indices[i];
                distances[indices[i]] = Math.Min(prevGap, fwdGap); // min(leftGap, rightGap)
                prevGap = fwdGap;
            }
        }

        // O(1) per query: read directly from the precomputed distances table
        for (var i = 0; i < queries.Length; i++)
            answer[i] = distances[queries[i]];

        return answer;
    }
}