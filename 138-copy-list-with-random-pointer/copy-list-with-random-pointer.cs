public class Solution
{
    public Node CopyRandomList(Node head)
    {
        var map = new Dictionary<Node, Node>();

        for (var node = head; node != null; node = node.next)
        {
            var copy = GetNode(node);
            copy.next = GetNode(node.next);
            copy.random = GetNode(node.random);
        }

        return GetNode(head);

        Node GetNode(Node node) => node == null ? null :
            map[node] = map.GetValueOrDefault(node) ?? new(node.val);
    }
}