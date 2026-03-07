public class Solution
{
    public int HeightOfTree(TreeNode root)
    {
        var height = 0;
        var queue = new Queue<TreeNode>([root]);

        while (queue.Any())
        {
            height += 1;
            var count = queue.Count;

            while (count --> 0)
            {
                var node = queue.Dequeue();

                if (IsLeaf(node))
                    continue;

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }
        }

        return height - 1;
    }

    private bool IsLeaf(TreeNode node) =>
        node.left != null && node.left.right == node;
}