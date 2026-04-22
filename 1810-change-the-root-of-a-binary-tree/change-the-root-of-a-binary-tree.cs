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
            var parent = node.parent;

            if (parent.left == node)
                parent.left = null;
            else
                parent.right = null;

            node.parent = node;
            node.right = node.left ?? node.right;
            node.left = parent;
        }
    }
}