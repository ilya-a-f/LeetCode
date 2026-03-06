public class Solution
{
    public int LevelMedian(TreeNode root, int level)
    {
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Any())
        {
            if (level-- == 0)
            {
                var nodes = queue.OrderBy(n => n.val).ToList();
                var middle = nodes.Count / 2;
                return nodes[middle].val;
            }

            var count = queue.Count;

            while (count --> 0)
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