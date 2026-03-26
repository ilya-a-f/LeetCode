public class Solution
{
    public int MaxSum(TreeNode root)
    {
        var adj = BuildAdjacencyDict();
        var path = new HashSet<int>();
        var result = int.MinValue;

        foreach (var start in adj.Keys)
            Dfs(start, 0);

        return result;

        void Dfs(TreeNode node, int pathSum)
        {
            if (!path.Add(node.val))
                return;

            pathSum += node.val;
            result = Math.Max(result, pathSum);

            foreach (var child in adj[node])
                Dfs(child, pathSum);

            path.Remove(node.val);
        }

        Dictionary<TreeNode, List<TreeNode>> BuildAdjacencyDict()
        {
            var dict = new Dictionary<TreeNode, List<TreeNode>>();
            var stack = new Stack<TreeNode>();
            stack.Push(root);

            while (stack.TryPop(out var node))
            {
                dict.TryAdd(node, new());

                if (node.left != null)
                {
                    stack.Push(node.left);
                    dict[node.left] = new();
                    dict[node].Add(node.left);
                    dict[node.left].Add(node);
                }

                if (node.right != null)
                {
                    stack.Push(node.right);
                    dict[node.right] = new();
                    dict[node].Add(node.right);
                    dict[node.right].Add(node);
                }
            }

            return dict;
        }
    }
}