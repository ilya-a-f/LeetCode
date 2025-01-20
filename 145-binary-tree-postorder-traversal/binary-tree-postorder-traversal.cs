public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        var last = null as TreeNode;
        var result = new List<int>();
        var stack = new Stack<TreeNode>();
        PushLeftNodes(root);
        //Console.WriteLine("stack=["+ string.Join(',', stack.Select(s => s.val))+']');

        while (stack.TryPeek(out var node))
        {
            //Console.WriteLine("peek=" + node.val + " last="+last?.val);
            //Console.WriteLine("stack=["+ string.Join(',', stack.Select(s => s.val))+']');            

            if (node.right == last || node.right == null)
            {
                result.Add(node.val);
                last = stack.Pop();
            }
            else
            {
                PushLeftNodes(node.right);
            }

            //Console.WriteLine();
        }

        return result;

        void PushLeftNodes(TreeNode node)
        {
            while (node != null)
            {
                stack.Push(node);
                node = node.left;
            }
        }
    }
}