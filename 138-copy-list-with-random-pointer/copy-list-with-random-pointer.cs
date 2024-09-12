/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;
    
    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

public class Solution
{
    public Node CopyRandomList(Node head)
    {
        var dict = new Dictionary<Node, Node>();
        return CopyNode(head);

        Node CopyNode(Node node)
        {
            if (node == null)
                return null;

            if (!dict.TryGetValue(node, out var copy))
            {
                copy = dict[node] = new Node(node.val);
                copy.next = CopyNode(node.next);
                copy.random = CopyNode(node.random);
            }
            
            return copy;
        }
    }
}