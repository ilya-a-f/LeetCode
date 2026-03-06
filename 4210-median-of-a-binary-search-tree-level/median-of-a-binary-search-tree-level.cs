public class Solution
{
    public int LevelMedian(TreeNode root, int level)
    {
        var queue = new Queue<TreeNode>([root]);

        while (queue.Any() && level --> 0)
        {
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

        if (!queue.Any())
            return -1;

        for (var i = queue.Count / 2; i > 0; i--)
            queue.Dequeue();

        return queue.Peek().val;
    }
}