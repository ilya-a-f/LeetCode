public class Solution
{
    public int LevelMedian(TreeNode root, int level)
    {
        var queue = new Queue<TreeNode>([root]);

        while (queue.Any())
        {
            if (level-- == 0)
            {
                var nodes = queue.OrderBy(n => n.val).ToList();
                return nodes[nodes.Count / 2].val;
            }

            for (var count = queue.Count; count > 0; count--)
            {
                var node = queue.Dequeue();

                if (node.left != null)
                    queue.Enqueue(node.left);
                
                if (node.right != null)
                    queue.Enqueue(node.right);
            }
        }

        return -1;
    }
}