public class Solution
{
    public int MaxSum(TreeNode root)
    {
        // Replace full bidirectional adjacency lists with a lean parent-only map
        var parentMap = new Dictionary<TreeNode, TreeNode>();
        var allNodes = new List<TreeNode>();
        BuildParentMap(root);

        var path = new HashSet<int>();
        var result = int.MinValue;

        foreach (var start in allNodes)
            Dfs(start, null, 0);

        return result;

        void Dfs(TreeNode node, TreeNode dfParent, int pathSum)
        {
            if (!path.Add(node.val))
                return;

            pathSum += node.val;
            result = Math.Max(result, pathSum);

            // Access children directly via tree pointers — no dictionary lookup required
            if (node.left != null && node.left != dfParent)
                Dfs(node.left, node, pathSum);
            if (node.right != null && node.right != dfParent)
                Dfs(node.right, node, pathSum);
            // Ascend to tree-parent via the lean map — one lookup instead of list iteration
            if (parentMap.TryGetValue(node, out var treeParent) && treeParent != dfParent)
                Dfs(treeParent, node, pathSum);

            path.Remove(node.val);
        }

        void BuildParentMap(TreeNode node)
        {
            allNodes.Add(node); // Collect all nodes as DFS starting candidates
            if (node.left != null)
            {
                parentMap[node.left] = node; // Store only the upward (child → parent) edge
                BuildParentMap(node.left);
            }
            if (node.right != null)
            {
                parentMap[node.right] = node; // Store only the upward (child → parent) edge
                BuildParentMap(node.right);
            }
        }
    }
}