public class Solution
{
    public IList<int> Postorder(Node root)
    {
        var stack = new Stack<(Node, int)>();
        var result = new List<int>();
        stack.Push((root, 0));

        while (stack.TryPop(out var next))
        {
            switch (next)
            {
                case (null, _):
                    break;

                case (var node, var child) when child == node.children.Count:
                    result.Add(node.val);
                    break;

                case (var node, var child) when child < node.children.Count:
                    stack.Push((node, child + 1));
                    stack.Push((node.children[child], 0));
                    break;
            }
        }

        return result;
    }
}