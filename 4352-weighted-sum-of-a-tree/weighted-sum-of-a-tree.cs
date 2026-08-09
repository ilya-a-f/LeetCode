public class Solution
{
    public long WeightedSum(int[] parent, int[] nums)
    {
        var result = 0L;
        var height = 0;
        var depths = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
            height = Math.Max(GetDepth(i), height);    

        for (var i = 0; i < nums.Length; i++)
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