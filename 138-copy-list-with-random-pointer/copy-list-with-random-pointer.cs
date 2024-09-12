public class Solution
{
    public Node CopyRandomList(Node head)
    {
        var map = new Dictionary<Node, Node>();
        return CopyNode(head);

        Node CopyNode(Node node)
        {
            if (node == null)
                return null;

            if (!map.ContainsKey(node))
            {
                map[node] = new Node(node.val);
                map[node].next = CopyNode(node.next);
                map[node].random = CopyNode(node.random);
            }
            
            return map[node];
        }
    }
}