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
                case ({ val: 0 }, true):
                    bools.Push(false);
                    break;

                case ({ val: 1 }, true):
                    bools.Push(true);
                    break;

                case ({ val: 2 }, true):
                    bools.Push(bools.Pop() | bools.Pop());
                    break;

                case ({ val: 3 }, true):
                    bools.Push(bools.Pop() & bools.Pop());
                    break;

                case (var node, false) when node != null:
                    nodes.Push((node, true));

                    if (node.left != null)
                        nodes.Push((node.left, false));
                    
                    if (node.right != null)
                        nodes.Push((node.right, false));

                    break;
            }
        }

        return bools.Pop();
    }
}