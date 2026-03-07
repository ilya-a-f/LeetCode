public class Solution
{
    public int HeightOfTree(TreeNode root)
    {
        var leafs = FindLeafs(root);
        var queue = new Queue<TreeNode>([root]);
        var height = 0;

        while (queue.Any())
        {
            height += 1;
            var count = queue.Count;

            while (count --> 0)
            {
                var node = queue.Dequeue();

                if (leafs.Contains(node))
                    continue;

                if (node.left != null)    
                    queue.Enqueue(node.left);
                
                if (node.right != null)
                    queue.Enqueue(node.right);
            }
        }

        return height - 1;
    }

    public HashSet<TreeNode> FindLeafs(TreeNode root)
    {
        var slow = root;
        var fast = root;

        do
        {
            slow = slow.left ?? slow.right;
            fast = fast.left ?? fast.right;
            fast = fast.left ?? fast.right;
        }
        while (fast != slow);

        var leafs = new HashSet<TreeNode>();

        while (leafs.Add(fast))
            fast = fast.left;

        return leafs;
    }
}