public class Solution
{
    public IList<int> Postorder(Node root)
    {
        var stack = new Stack<(Node, bool)>();
        var result = new List<int>();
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
                    for (var i = 1; i <= node.children.Count; i++)
                        stack.Push((node.children[^i], false));

                    break;
            }
        }

        return result;
    }
}