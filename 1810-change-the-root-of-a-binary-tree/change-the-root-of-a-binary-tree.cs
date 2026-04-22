public class Solution
{
    public Node FlipBinaryTree(Node root, Node leaf)
    {
        for (var node = leaf; node != root;)
            node = Reroot(node);

        return leaf;

        static Node Reroot(Node node)
        {
            var p = node.parent;
            node.right = node.left ?? node.right;
            (node.parent, node.left) = (node, node.parent);
            (p.left == node ? ref p.left : ref p.right) = null;
            return p;
        }
    }
}