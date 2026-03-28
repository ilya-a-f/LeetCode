public class CBTInserter
{
    int count;
    TreeNode root;

    public TreeNode Get_root() => root;

    public CBTInserter(TreeNode root)
    {
        this.root = root;
        CountNodes(this.root);

        void CountNodes(TreeNode node)
        {
            if (node != null)
            {
                count += 1;
                CountNodes(node.left);
                CountNodes(node.right);
            }
        }
    }

    public int Insert(int val)
    {
        count += 1;
        var node = root;
        var mask = 1 << int.Log2(count);

        while ((mask >>>= 1) != 1)
        {
            if ((count & mask) == 0)
                node = node.left;
            else
                node = node.right;
        }

        if ((count & 1) == 0)
            node.left = new(val);
        else
            node.right = new(val);

        return node.val;
    }
}