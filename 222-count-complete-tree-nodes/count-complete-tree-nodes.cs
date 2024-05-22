public class Solution
{
    public int CountNodes(TreeNode root)
    {
        // Constraints
        var min = 0;
        var max = 50_000;

        var dummy = new TreeNode(int.MinValue, null, root);

        while (min < max)
        {
            var mid = min + (max - min) / 2;
            var path = Convert.ToString(mid, 2).TrimStart('0');

            if (CheckNodeExists(dummy, path))
                min = mid + 1;
            else
                max = mid;
        }

        return min - 1;
    }

    public bool CheckNodeExists(TreeNode root, ReadOnlySpan<char> path) =>
        root == null ? false : path switch
        {
            [       ] => true,
            ['0', ..] => CheckNodeExists(root.left, path[1..]),
            ['1', ..] => CheckNodeExists(root.right, path[1..]),
        };
}