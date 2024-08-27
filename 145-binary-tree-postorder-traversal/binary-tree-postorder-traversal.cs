public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        var result = new List<int>();
        var stack = new Stack<(TreeNode node, bool visited)>();
        stack.Push((root, false));

        while (stack.TryPop(out var next))
        {
            switch (next)
            {
                case (null, _):
                    break;

                case (var node, true):
                    result.Add(node.val);
                    break;

                case (var node, false):
                    stack.Push((node, true));
                    stack.Push((node.right, false));
                    stack.Push((node.left, false));
                    break;
            }
        }

        return result;
    }
}