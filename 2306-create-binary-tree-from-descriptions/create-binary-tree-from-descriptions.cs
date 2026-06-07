public class Solution
{
    public TreeNode CreateBinaryTree(int[][] descriptions)
    {
        var roots = new HashSet<TreeNode>();
        var nodes = new Dictionary<int, TreeNode>();

        foreach (var description in descriptions)
        {
            var parent = description[0];
            var child  = description[1];
            var isLeft = description[2];

            if (TryAddNode(parent, out var parentNode))
            {
                roots.Add(parentNode);
            }

            if (!TryAddNode(child, out var childNode))
            {
                roots.Remove(childNode);
            }

            if (isLeft == 1)
            {
                parentNode.left = childNode;
            }
            else
            {
                parentNode.right = childNode;
            }
        }

        return roots.Single();

        bool TryAddNode(int value, out TreeNode node)
        {
            var exists = nodes.ContainsKey(value);
            node = nodes[value] = nodes.GetValueOrDefault(value) ?? new TreeNode(value);
            return !exists;
        }
    }
}