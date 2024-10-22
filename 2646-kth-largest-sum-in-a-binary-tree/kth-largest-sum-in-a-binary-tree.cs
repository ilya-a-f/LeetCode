public class Solution
{
    public long KthLargestLevelSum(TreeNode root, int k)
    {
        var result = EnumerateLevels(root)
            .Select(level => level.Sum(node => (long)node.val))
            .OrderByDescending(sum => sum)
            .Skip(k - 1)
            .FirstOrDefault(-1);

        return result;
    }

    public IEnumerable<TreeNode[]> EnumerateLevels(TreeNode root)
    {
        var level = new[] { root };
        while (level.Any())
        {
            yield return level;
            level = level
                .SelectMany(node => new[] { node.left, node.right })
                .Where(node => node != null)
                .ToArray();
        }
    }
}