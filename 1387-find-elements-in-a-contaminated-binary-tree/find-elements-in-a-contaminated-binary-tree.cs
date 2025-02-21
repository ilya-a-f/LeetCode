public class FindElements
{
    HashSet<int> values = new();

    public FindElements(TreeNode root)
    {
        RecoverTree(root, 0);
    }
    
    public bool Find(int target)
    {
        return values.Contains(target);
    }

    private void RecoverTree(TreeNode node, int x)
    {
        if (node != null)
        {
            node.val = x;
            values.Add(x);
            RecoverTree(node.left, 2 * x + 1);
            RecoverTree(node.right, 2 * x + 2);
        }
    }
}