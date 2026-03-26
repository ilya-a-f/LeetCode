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
            if (path.Add(node.val))
            {
                sum += node.val;
                result = Math.Max(result, sum);
                var children = new[] { node.left, node.right, parents[node] };

                foreach (var child in children)
                {
                    if (child != null && child != parent)
                        Dfs(child, node, sum);
                }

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