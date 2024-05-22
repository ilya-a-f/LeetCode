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
            var res = Dfs(dummy, path);

            if (!res)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }
        Console.WriteLine(left);

        return left - 1;

        bool Dfs(TreeNode root, ReadOnlySpan<char> path)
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
                return Dfs(root.left, path[1..]);
            else
                return Dfs(root.right, path[1..]);
        }
    }
}