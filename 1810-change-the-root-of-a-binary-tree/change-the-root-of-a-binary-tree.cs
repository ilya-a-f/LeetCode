public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        var node = leaf;

        while (node != root)
        {
            var next = node.parent;
            Reroot(node);
            node = next;
        }

        return leaf;

        static void Reroot(Node node)
        {
            var p = node.parent;
            node.right = node.left ?? node.right;
            (node.parent, node.left) = (node, node.parent);
            (p.left == node ? ref p.left : ref p.right) = null;
        }
    }
}