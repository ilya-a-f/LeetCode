public class Solution
{
    public int SumOfLeftLeaves(TreeNode root)
    {
        var sum = 0;
        var nodeStack = new Stack<TreeNode>();
        var isLeftStack = new Stack<bool>();
        nodeStack.Push(root);
        isLeftStack.Push(false);

        while (nodeStack.Any())
        {
            var node = nodeStack.Pop();
            var isLeft = isLeftStack.Pop();

            if (node != null)
            {
                var isLeaf = (node.left == null && node.right == null);
                sum += (isLeaf && isLeft) ? node.val : 0;
                nodeStack.Push(node.left);
                nodeStack.Push(node.right);
                isLeftStack.Push(true);
                isLeftStack.Push(false);
            }
        }

        return sum;        
    }
}