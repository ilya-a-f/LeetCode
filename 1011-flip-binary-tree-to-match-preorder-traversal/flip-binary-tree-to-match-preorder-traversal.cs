public class Solution
{
    public IList<int> FlipMatchVoyage(TreeNode root, int[] voyage)
    {
        var result = new List<int>();
        var dict = voyage.Select((v, i) => (v, i)).ToDictionary();

        if (!Dfs(root, 0, voyage.Length - 1))
            return [-1];

        return result;

        bool Dfs(TreeNode node, int start, int end)
        {
            if (node == null)
                return true;

            if (start > end || node.val != voyage[start])
                return false;

            if (node.left == null)
                return Dfs(node.right, start + 1, end);

            if (node.right == null)
                return Dfs(node.left, start + 1, end);

            var leftIndex = dict[node.left.val];
            var rightIndex = dict[node.right.val];

            if (int.Clamp(leftIndex, start, end) != leftIndex ||
                int.Clamp(rightIndex, start, end) != rightIndex)
                return false;

            if (leftIndex == start + 1)
            {
                return Dfs(node.left, start + 1, rightIndex - 1) &&
                    Dfs(node.right, rightIndex, end);
            }

            if (rightIndex == start + 1)
            {
                result.Add(node.val);
                return Dfs(node.right, rightIndex, leftIndex - 1) &&
                    Dfs(node.left, leftIndex, end);
            }

            return false;
        }
    }
}