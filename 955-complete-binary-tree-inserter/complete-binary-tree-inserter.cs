public class CBTInserter
{
    int count = 0;

    TreeNode dummy = new(int.MinValue);

    public TreeNode Get_root() => dummy.right;

    public CBTInserter(TreeNode root)
    {
        CountNodes(root);
        dummy.right = root;

        void CountNodes(TreeNode node)
        {
            if (node != null)
            {
                count += 1;
                CountNodes(node.left);

                if (node.left != null)
                    CountNodes(node.right);
            }
        }
    }
    
    public int Insert(int val)
    {
        count += 1;
        var node = dummy;
        var mask = 1 << int.Log2(count) + 1;

        while ((mask >>>= 1) != 1)
        {
            node = (count & mask) == 0 ?
                node.left : node.right;
        }

        if ((count & 1) == 0)
            node.left = new(val);
        else
            node.right = new(val);

        return node.val;
    }
}