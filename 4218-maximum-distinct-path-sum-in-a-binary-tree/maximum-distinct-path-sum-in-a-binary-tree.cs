public class Solution
{
    public int MaxSum(TreeNode root)
    {
        var parents = new Dictionary<TreeNode, TreeNode>();
        parents[root] = null;
        BuildAdjacencyDict(root);

        var result = int.MinValue;
        var path = new HashSet<int>();

        foreach (var start in parents.Keys)
            Dfs(start, parent: null, sum: 0);

        return result;

        void Dfs(TreeNode node, TreeNode parent, int sum)
        {
            if (node != null && path.Add(node.val))
            {
                sum += node.val;
                result = Math.Max(result, sum);

                if (node.left != parent)
                    Dfs(node.left, node, sum);

                if (node.right != parent)
                    Dfs(node.right, node, sum);

                if (parents[node] != parent)
                    Dfs(parents[node], node, sum);

                path.Remove(node.val);
            }
        }

        void BuildAdjacencyDict(TreeNode node)
        {
            if (node.left != null)
            {
                parents[node.left] = node;
                BuildAdjacencyDict(node.left);
            }

            if (node.right != null)
            {
                parents[node.right] = node;
                BuildAdjacencyDict(node.right);
            }
        }
    }
}