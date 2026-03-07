public class Solution
{
    public int HeightOfTree(TreeNode root)
    {
        var height = 0;
        var queue = new Queue<TreeNode>([root]);

        while (queue.Count > 0)
        {
            for (var i = queue.Count; i > 0; i--)
            {
                var node = queue.Dequeue();

                if (node.left != null &&
                    node.left.right != node)
                    queue.Enqueue(node.left);

                if (node.right != null &&
                    node.right.left != node)
                    queue.Enqueue(node.right);
            }

            height += queue.Count > 0 ? 1 : 0;
        }

        return height;
    }
}