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
            Dfs(start, source: null, sum: 0);

        return result;

        void Dfs(TreeNode node, TreeNode source, int sum)
        {
            if (node == null || !path.Add(node.val))
                return;

            sum += node.val;
            result = Math.Max(result, sum);

            if (node.left != source)
                Dfs(node.left, node, sum);

            if (node.right != source)
                Dfs(node.right, node, sum);

            if (parents[node] != source)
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