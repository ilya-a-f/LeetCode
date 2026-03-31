public class Solution
{
    public Node Flatten(Node head)
    {
        var nodes = new List<Node>();
        CollectNodes(head);
        Node prev = null;

        foreach (var node in nodes)
        {
            node.next = null;
            node.prev = prev;
            node.child = null;
            
            if (prev != null)
                prev.next = node;
            
            prev = node;
        }

        return nodes.FirstOrDefault();

        void CollectNodes(Node node)
        {
            if (node != null)
            {
                nodes.Add(node);
                CollectNodes(node.child);
                CollectNodes(node.next);
            }
        }
    }
}