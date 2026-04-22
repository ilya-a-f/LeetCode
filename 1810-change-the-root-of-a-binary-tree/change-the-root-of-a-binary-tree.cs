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
            ((node.parent.left == node)
                ? ref node.parent.left
                : ref node.parent.right) = null;
            
            node.right = node.left ?? node.right;
            (node.parent, node.left) = (node, node.parent);
        }
    }
}