public class Solution
{
    public int CountDominantNodes(TreeNode root)
    {
        var result = 0;
        var stack = new Stack<(TreeNode, bool)>();
        var maxValues = new Stack<int>();
        stack.Push((root, false));

        while (stack.Count > 0)
        {
            switch (stack.Pop())
            {
                case (null, _):
                    maxValues.Push(0);
                    break;

                case (var node, false):
                    stack.Push((node, true));
                    stack.Push((node.left, false));
                    stack.Push((node.right, false));
                    break;

                case (var node, true):
                    var max1 = maxValues.Pop();
                    var max2 = maxValues.Pop();
                    var max = Math.Max(max1, max2);
                    result += node.val >= max ? 1 : 0;
                    maxValues.Push(Math.Max(node.val, max));
                    break;
            }
        }

        return result;
    }
}