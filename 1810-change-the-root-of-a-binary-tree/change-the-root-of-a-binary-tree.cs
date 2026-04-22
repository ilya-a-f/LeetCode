public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        Node curr = leaf;
        Node prev = null;

        while (curr != root)
        {
            var next = Reroot(curr, prev);
            (prev, curr) = (curr, next);
        }

        curr.parent = prev;
        return leaf;

        static Node Reroot(Node curr, Node prev)
        {
            var p = curr.parent;
            (p.left == curr ? ref p.left : ref p.right) = null;
            curr.right = curr.left ?? curr.right;
            curr.left = curr.parent;
            curr.parent = prev;
            return p;
        }
    }
}