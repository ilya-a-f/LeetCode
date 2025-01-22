public class Solution
{
    enum State { Pre, In, Post };

    public TreeNode BstToGst(TreeNode root)
    {
        var sum = 0;
        var srcStack = new Stack<(TreeNode, State)>();
        var dstStack = new Stack<TreeNode>();
        var sumStack = new Stack<int>();
        srcStack.Push((root, State.Pre));

        while (srcStack.TryPop(out var next))
        {
            switch (next)
            {
                case (null, _):
                    //Console.WriteLine("null");
                    dstStack.Push(null);
                    break;
                
                case (var node, State.Pre):
                    //Console.WriteLine(node.val + " Pre");
                    srcStack.Push((node, State.In));
                    srcStack.Push((node.right, State.Pre));
                    break;

                case (var node, State.In):                    
                    //Console.WriteLine(node.val + " In");
                    sumStack.Push(sum += node.val);
                    srcStack.Push((node, State.Post));
                    srcStack.Push((node.left, State.Pre));
                    break;
                
                case (var node, State.Post):
                    //Console.WriteLine(node.val + " Post");
                    var val = sumStack.Pop();
                    var left = dstStack.Pop();
                    var right = dstStack.Pop();
                    var newNode = new TreeNode(val, left, right);
                    dstStack.Push(newNode);
                    break;
            }
        }

        return dstStack.Pop();
    }
}