public class Solution
{
    public long WeightedSum(int[] parent, int[] nums)
    {
        var height = 0;
        var result = 0L;
        var n = nums.Length;
        var depths = new int[n];

        for (var i = 0; i < n; i++)
            height = Math.Max(height, GetDepth(i));

        for (var i = 0; i < n; i++)
            result += 1L * nums[i] * (height - depths[i] + 1);

        return result;

        int GetDepth(int node)
        {
            if (node == -1)
                return 0;

            if (depths[node] == 0)
            {
                var p = parent[node];
                depths[node] = GetDepth(p) + 1;
            }

            return depths[node];
        }
    }
}