public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        var result = new List<int>();
        var stack = new Stack<(TreeNode, bool)>();
        stack.Push((root, false));

        while (stack.Any())
        {
            var (node, visited) = stack.Pop();

            if (node != null)
            {
                if (visited)
                {
                    result.Add(node.val);
                }
                else
                {
                    stack.Push((node, true));
                    stack.Push((node.right, false));
                    stack.Push((node.left, false));
                }
            }
        }

        return result;
    }
}