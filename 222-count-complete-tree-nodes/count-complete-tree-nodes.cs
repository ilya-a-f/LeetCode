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
            var path = Convert.ToString(mid, 2).TrimStart('0');

            if (CheckNodeExists(path, dummy))
                left = mid + 1;
            else
                right = mid;
        }

        return left - 1;

        bool CheckNodeExists(string path, TreeNode root) => (path, root) switch
        {
            ([], _) => root != null,
            (_, null) => false,
            (['0', ..], _) => CheckNodeExists(path[1..], root.left),
            (['1', ..], _) => CheckNodeExists(path[1..], root.right),
        };
    }
}