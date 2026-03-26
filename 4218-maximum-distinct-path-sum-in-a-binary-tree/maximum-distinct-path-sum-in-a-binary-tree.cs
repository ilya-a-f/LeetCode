public class Solution
{
    public int MaxSum(TreeNode root)
    {
        var parents = new Dictionary<TreeNode, TreeNode>();
        parents[root] = null;
        BuildParentsDict(root);

        var result = int.MinValue;
        var path = new HashSet<int>();

        foreach (var start in parents.Keys)
            Dfs(start, prev: null, sum: 0);

        return result;

        void Dfs(TreeNode node, TreeNode prev, int sum)
        {
            if (node == null || !path.Add(node.val))
                return;

            sum += node.val;
            result = Math.Max(result, sum);

            if (node.left != prev)
                Dfs(node.left, node, sum);

            if (node.right != prev)
                Dfs(node.right, node, sum);

            if (parents[node] != prev)
                Dfs(parents[node], node, sum);

            path.Remove(node.val);
        }

        void BuildParentsDict(TreeNode node)
        {
            if (node.left != null)
            {
                parents[node.left] = node;
                BuildParentsDict(node.left);
            }

            if (node.right != null)
            {
                parents[node.right] = node;
                BuildParentsDict(node.right);
            }
        }
    }
}