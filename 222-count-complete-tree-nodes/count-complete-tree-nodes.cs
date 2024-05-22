public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var min = 1;
        var max = int.MaxValue;
        var dummy = new TreeNode(int.MinValue, null, root);

        while (min < max)
        {
            var mid = min + (max - min) / 2;
            var path = Convert.ToString(mid, 2);

            if (CheckNodeExists(dummy, path))
                min = mid + 1;
            else
                max = mid;
        }

        return min - 1;
    }

    public bool CheckNodeExists(TreeNode root, ReadOnlySpan<char> path)
    {
        return root != null && path switch
        {
            [       ] => true,
            ['0', ..] => CheckNodeExists(root.left, path[1..]),
            ['1', ..] => CheckNodeExists(root.right, path[1..]),
        };
    }
}