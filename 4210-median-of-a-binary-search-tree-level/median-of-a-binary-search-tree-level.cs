public class Solution
{
    public int LevelMedian(TreeNode root, int level)
    {
        var queue = new Queue<TreeNode>([root]);

        for (var current = 0; queue.Any(); current++)
        {
            if (current == level)
            {
                for (var i = queue.Count / 2; i > 0; i--)
                    queue.Dequeue();

                return queue.Peek().val;
            }

            for (var i = queue.Count; i > 0; i--)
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