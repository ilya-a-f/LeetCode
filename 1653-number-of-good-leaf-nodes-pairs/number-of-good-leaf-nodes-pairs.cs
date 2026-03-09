public class Solution
{
    public int CountPairs(TreeNode root, int distance)
    {
        var result = 0;
        Dfs(root);
        return result;
        
        int[] Dfs(TreeNode node)
        {
            var distances = new int[distance];

            if (node == null)
            {
                return distances;
            }

            if (node.left == null && node.right == null)
            {
                distances[0] = 1;
                return distances;
            }

            var left = Dfs(node.left);
            var right = Dfs(node.right);

            for (var i = 0; i < distance; i++)
            for (var j = 0; j < distance; j++)
            {
                if (i + j <= distance - 2)
                {
                    result += left[i] * right[j];
                }
            }

            for (var i = 1; i < distance; i++)
            {
                distances[i] += left[i - 1];
                distances[i] += right[i - 1];
            }

            return distances;
        }
    }
}