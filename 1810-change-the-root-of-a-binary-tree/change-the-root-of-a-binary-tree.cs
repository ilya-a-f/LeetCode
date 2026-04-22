/* left right parent */

public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        var cur = leaf;

        while (cur != root)
        {
            var parent = cur.parent;
            Reroot(cur);
            cur = parent;
        }

        return leaf;

        static void Reroot(Node node)
        {
            var left = node.left;
            var right = node.right;
            var parent = node.parent;

            node.parent = node;
            node.right = left ?? right;
            node.left = parent;

            if (parent.left == node)
                parent.left = null;
            else
                parent.right = null;
        }
    }
}