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
            if (node == null)
                return;

            count += 1;
            CountNodes(node.left);

            if (node.left != null)
                CountNodes(node.right);
        }
    }
    
    public int Insert(int val)
    {
        count += 1;
        var node = dummy;
        var path = Convert.ToString(count, 2).AsSpan();

        foreach (var d in path[..^1])
        {
            if (d == '0')
                node = node.left;
            else
                node = node.right;
        }

        if (path[^1] == '0')
            node.left = new(val);
        else
            node.right = new(val);

        return node.val;
    }
}