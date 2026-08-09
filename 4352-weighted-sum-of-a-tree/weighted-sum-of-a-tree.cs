public class Solution
{
    public long WeightedSum(int[] parent, int[] nums)
    {
        var (result, maxDepth, totalSum) = (0L, 0L, 0L);
        var queue = new Queue<(int Node, int Depth)>();
        var children = BuildChildrenArr(parent);
        queue.Enqueue((0, 0));

        while (queue.TryDequeue(out var curr))
        {
            result -= 1L * nums[curr.Node] * curr.Depth;
            maxDepth = Math.Max(maxDepth, curr.Depth);
            totalSum += nums[curr.Node];

            foreach (var child in children[curr.Node])
                queue.Enqueue((child, curr.Depth + 1));
        }

        result += (maxDepth + 1) * totalSum;
        return result;
    }

    List<int>[] BuildChildrenArr(int[] parent)
    {
        var n = parent.Length;
        var arr = new List<int>[n];

        for (var i = 0; i < n; i++)
        {
            var p = parent[i];
            arr[i] ??= new();
            if (p != -1)
            {
                arr[p] ??= new();
                arr[p].Add(i);
            }
        }

        return arr;
    }
}