public class Solution
{
    public long WeightedSum(int[] parent, int[] nums)
    {
        var result = 0L;
        var maxDepth = 0;
        var n = parent.Length;
        var sum = 0L;
        var children = parent.Index().ToLookup(a => a.Item, a => a.Index);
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
}