public class Solution
{
    public TreeNode BstToGst(TreeNode root)
    {
        var sum = 0;
        var stack = new Stack<TreeNode>();
        var children = new Stack<TreeNode>();
        PushRightNodes(root);

        while (stack.TryPop(out var node))
        {            
            node.val = sum += node.val;
            //Console.WriteLine($"node={node.val} sum={sum}");
            PushRightNodes(node.left);
        }

        return root;

        void PushRightNodes(TreeNode node)
        {
            while (node != null)
            {
                stack.Push(node);
                node = node.right;
            }
        }
    }
}