public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        Node curr = leaf;
        Node prev = null;

        while (curr != root)
        {
            var next = curr.parent;

            curr.right = curr.left ?? curr.right;
            curr.parent = prev;
            curr.left = next;

            (next.left == curr ? ref next.left : ref next.right) = null;

            prev = curr;
            curr = next;
        }

        curr.parent = prev;
        return leaf;
    }
}