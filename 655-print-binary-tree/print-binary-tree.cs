public class Solution
{
    public IList<IList<string>> PrintTree(TreeNode root)
    {
        var height = GetHeight(root);
        var result = InitResult(height);

        var n = result[0].Count;
        PrintNode(root, 0, (n - 1) / 2);
        return result;

        void PrintNode(TreeNode node, int r, int c)
        {
            if (node == null)
                return;

            var offset = 1 << height - r - 1;
            result[r][c] = node.val.ToString();
            PrintNode(node.left, r + 1, c - offset);
            PrintNode(node.right, r + 1, c + offset);
        }
    }

    IList<IList<string>> InitResult(int height)
    {
        var m = height + 1;
        var n = (1 << height + 1) - 1;
        var result = new IList<string>[m];

        for (var i = 0; i < m; i++)
        {
            var row = new string[n];
            Array.Fill(row, string.Empty);
            result[i] = row;
        }

        return result;
    }

    int GetHeight(TreeNode node)
    {
        if (node == null)
            return -1;

        var left = GetHeight(node.left);
        var right = GetHeight(node.right);
        return Math.Max(left, right) + 1;
    }
}