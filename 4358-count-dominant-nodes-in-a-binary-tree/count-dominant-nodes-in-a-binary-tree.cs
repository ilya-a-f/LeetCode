public class Solution
{
    public int CountDominantNodes(TreeNode root)
    {
        var result = 0;
        var nodes = new Stack<(TreeNode, bool)>();
        var maxValues = new Stack<int>();
        nodes.Push((root, false));

        while (nodes.Count > 0)
        {
            switch (nodes.Pop())
            {
                case (null, _):
                    maxValues.Push(0);
                    break;

                case (var node, false):
                    nodes.Push((node, true));
                    nodes.Push((node.left, false));
                    nodes.Push((node.right, false));
                    break;

                case (var node, true):
                    var max = node.val;
                    max = Math.Max(max, maxValues.Pop());
                    max = Math.Max(max, maxValues.Pop());
                    maxValues.Push(max);
                    result += node.val == max ? 1 : 0;
                    break;
            }
        }

        return result;
    }
}