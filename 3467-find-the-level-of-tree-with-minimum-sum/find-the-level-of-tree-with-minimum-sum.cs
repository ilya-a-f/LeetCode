public class Solution
{
    public int MinimumLevel(TreeNode root)
    {
        var (resLevel, resSum) = (0, long.MaxValue);
        var (curLevel, curSum) = (0, 0L);
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Any())
        {
            curSum = 0L;
            curLevel += 1;

            for (int i = 0, count = queue.Count; i < count; i++)
            {
                var node = queue.Dequeue();
                curSum += node.val;

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            if (resSum > curSum)
            {
                resSum = curSum;
                resLevel = curLevel;
            }
        }

        return resLevel;
    }
}