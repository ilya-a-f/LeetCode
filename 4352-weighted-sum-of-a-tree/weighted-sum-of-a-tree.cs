public class Solution
{
    public long WeightedSum(int[] parent, int[] nums)
    {
        var result = 0L;
        var maxDepth = 0;
        var sum = 0L;
        var children = BuildAdjacencyArr(parent);
        var stack = new Stack<(int Node, int Depth)>();
        stack.Push((0, 0));

        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();
            sum += nums[node];
            result -= 1L * nums[node] * depth;
            maxDepth = Math.Max(depth, maxDepth);

            foreach (var child in children[node])
                stack.Push((child, depth + 1));
        }

        result += (maxDepth + 1) * sum;
        return result;
    }

    List<int>[] BuildAdjacencyArr(int[] parent)
    {
        var n = parent.Length;
        var arr = new List<int>[n];

        for (var i = 0; i < n; i++)
            arr[i] = new List<int>();
        
        for (var i = 0; i < n; i++)
        {
            if (parent[i] != -1)
                arr[parent[i]].Add(i);
        }

        return arr;
    }
}