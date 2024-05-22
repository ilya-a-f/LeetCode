public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var left = 0;
        var right = int.MaxValue;
        var dummy = new TreeNode { val = int.MinValue, right = root };

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var path = Convert.ToString(mid, 2).TrimStart('0');

            if (CheckNodeExists(dummy, path))
                left = mid + 1;
            else
                right = mid;
        }

        return left - 1;
    }

    public bool CheckNodeExists(TreeNode root, ReadOnlySpan<char> path) =>
        root == null ? false : path switch
        {
            [       ] => true,
            ['0', ..] => CheckNodeExists(root.left, path[1..]),
            ['1', ..] => CheckNodeExists(root.right, path[1..]),
        };
}