public class Solution
{
    public bool EvaluateTree(TreeNode root)
    {
        var nodes = new Stack<(TreeNode, bool)>();
        var bools = new Stack<bool>();
        nodes.Push((root, false));

        while (nodes.Any())
        {
            switch (nodes.Pop())
            {
                case ({ val: 0 }, _):
                    bools.Push(false);
                    break;

                case ({ val: 1 }, _):
                    bools.Push(true);
                    break;

                case ({ val: 2 }, true):
                    bools.Push(bools.Pop() | bools.Pop());
                    break;

                case ({ val: 3 }, true):
                    bools.Push(bools.Pop() & bools.Pop());
                    break;

                case (var node, false):
                    nodes.Push((node, true));
                    nodes.Push((node.left, false));
                    nodes.Push((node.right, false));
                    break;
            }
        }

        return bools.Pop();
    }
}