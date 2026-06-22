public class Solution
{
    private static readonly Node NullNode = new Node();

    public NodeCopy CopyRandomBinaryTree(Node root)
    {
        var map = new Dictionary<Node, NodeCopy>
        {
            [NullNode] = null,
        };
        
        var stack = new Stack<(Node node, bool visited)>();
        stack.Push((root, false));

        while (stack.Any())
        {
            switch (stack.Pop())
            {
                case (null, _):
                    continue;
                
                case (Node node, false) when map.ContainsKey(node):
                    continue;
                
                case (Node node, false) when !map.ContainsKey(node):
                    map[node] = new NodeCopy(node.val);
                    stack.Push((node, true));
                    stack.Push((node.left, false));
                    stack.Push((node.right, false));
                    stack.Push((node.random, false));
                    break;
                
                case (Node node, true):
                    var copy = map[node];
                    copy.left = map[node.left ?? NullNode];
                    copy.right = map[node.right ?? NullNode];
                    copy.random = map[node.random ?? NullNode];
                    break;
            }
        }

        return map[root ?? NullNode];
    }
}