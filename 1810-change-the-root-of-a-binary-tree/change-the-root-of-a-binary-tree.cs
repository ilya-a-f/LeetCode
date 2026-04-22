/* left right parent */

public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        var cur = leaf;
        Node prev = null;

        while (cur != root)
        {
            var parent = cur.parent;
            Reroot(cur, prev);
            prev = cur;
            cur = parent;
        }

        cur.parent = prev;
        return leaf;

        static void Reroot(Node node, Node prev)
        {
            var left = node.left;
            var right = node.right;
            var parent = node.parent;

            node.right = left ?? right;
            node.left = parent;

            if (parent.left == node)
                parent.left = null;
            else
                parent.right = null;

            node.parent = prev;
        }
    }
}