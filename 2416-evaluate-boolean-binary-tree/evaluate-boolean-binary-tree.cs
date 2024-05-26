public class Solution
{
    public bool EvaluateTree(TreeNode root)
    {
        var nodes = new Stack<(TreeNode, bool)>();
        var results = new Stack<bool>();
        nodes.Push((root, false));

        while (nodes.Any())
        {
            switch (nodes.Pop())
            {
                case ({ val: 0 }, false):
                    results.Push(false);
                    break;

                case ({ val: 1 }, false):
                    results.Push(true);
                    break;

                case ({ val: 2 }, true):
                    results.Push(results.Pop() | results.Pop());
                    break;

                case ({ val: 3 }, true):
                    results.Push(results.Pop() & results.Pop());
                    break;

                case (var node, false):
                    nodes.Push((node, true));
                    nodes.Push((node.left, false));
                    nodes.Push((node.right, false));
                    break;
            }
        }

        return results.Pop();
    }
}