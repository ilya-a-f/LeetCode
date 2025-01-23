public class Solution
{
    private enum State { Pre, In, Post };

    public TreeNode BstToGst(TreeNode root)
    {
        var sum = 0;
        var sumStack = new Stack<int>();
        var dstStack = new Stack<TreeNode>();
        var srcStack = new Stack<(TreeNode, State)>();
        srcStack.Push((root, State.Pre));

        while (srcStack.TryPop(out var pop))
        {
            switch (pop)
            {
                case (null, _):
                    dstStack.Push(null);
                    break;

                case (var node, State.Pre):
                    srcStack.Push((node, State.In));
                    srcStack.Push((node.right, State.Pre));
                    break;

                case (var node, State.In):
                    sumStack.Push(sum += node.val);
                    srcStack.Push((node, State.Post));
                    srcStack.Push((node.left, State.Pre));
                    break;

                case (var node, State.Post):
                    var val = sumStack.Pop();
                    var left = dstStack.Pop();
                    var right = dstStack.Pop();
                    dstStack.Push(new (val, left, right));
                    break;
            }
        }

        return dstStack.Pop();
    }
}