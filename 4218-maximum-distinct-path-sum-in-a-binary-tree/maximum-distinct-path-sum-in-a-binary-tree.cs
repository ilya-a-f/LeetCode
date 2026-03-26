public class Solution
{
    public int MaxSum(TreeNode root)
    {
        var dict = new Dictionary<TreeNode, List<TreeNode>>();
        dict[root] = new List<TreeNode>(3);
        BuildAdjacencyDict(root);

        var path = new HashSet<int>();
        var result = int.MinValue;

        foreach (var start in dict.Keys)
            Dfs(start, null, 0);

        return result;

        void Dfs(TreeNode node, TreeNode parent, int pathSum)
        {
            if (!path.Add(node.val))
                return;

            pathSum += node.val;
            result = Math.Max(result, pathSum);

            foreach (var child in dict[node])
            {
                if (child != parent)
                    Dfs(child, node, pathSum);
            }

            path.Remove(node.val);
        }

        void BuildAdjacencyDict(TreeNode node)
        {
            if (node.left != null)
            {
                dict[node.left] = new(3);
                dict[node].Add(node.left);
                dict[node.left].Add(node);
                BuildAdjacencyDict(node.left);
            }

            if (node.right != null)
            {
                dict[node.right] = new(3);
                dict[node].Add(node.right);
                dict[node.right].Add(node);
                BuildAdjacencyDict(node.right);
            }
        }
    }
}