public class Solution
{
    public Node CopyRandomList(Node head)
    {
        var map = new Dictionary<Node, Node>();

        for (var node = head; node != null; node = node.next)
        {
            var copy = GetNodeCopy(node);
            copy.next = GetNodeCopy(node.next);
            copy.random = GetNodeCopy(node.random);
        }

        return GetNodeCopy(head);

        Node GetNodeCopy(Node node) => node switch
        {
            null => null,
            _ when map.TryGetValue(node, out var copy) => copy,
            _ => map[node] = new Node(node.val),
        };
    }
}