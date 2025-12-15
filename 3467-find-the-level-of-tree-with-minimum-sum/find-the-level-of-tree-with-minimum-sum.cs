public class Solution
{
    public int MinimumLevel(TreeNode root)
    {
        var (resLvl, resSum) = (0, long.MaxValue);
        var (curLvl, curSum) = (0, 0L);

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            curSum = 0;
            curLvl += 1;
            var count = queue.Count;

            for (var i = 0; i < count; i++)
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
                resLvl = curLvl;
            }
        }

        return resLvl;
    }
}