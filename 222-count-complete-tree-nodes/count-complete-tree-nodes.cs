public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var left = 0;
        var right = int.MaxValue;
        var dummy = new TreeNode { val = -1, right = root };

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var path = Convert.ToString(mid, 2).TrimStart('0').AsSpan();

            if (CheckNodeExists(dummy, path))
                left = mid + 1;
            else
                right = mid;
        }

        return left - 1;

        bool CheckNodeExists(TreeNode root, ReadOnlySpan<char> path)
        {
            if (path.IsEmpty)
            {
                return root != null;
            }
            else if (root == null)
            {
                return false;
            }
            else if (path[0] == '0')
                return CheckNodeExists(root.left, path[1..]);
            else
                return CheckNodeExists(root.right, path[1..]);
        }
    }
}