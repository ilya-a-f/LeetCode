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

        var half = queue.Count / 2;
        var nodes = queue.ToArray();
        var median = nodes.ElementAtOrDefault(half);
        return median?.val ?? -1;
    }
}