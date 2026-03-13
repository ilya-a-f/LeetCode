public class Solution
{
    public int PseudoPalindromicPaths(TreeNode root)
    {
        var freq = new int[10];
        return Dfs(root, freq);

        static int Dfs(TreeNode node, int[] freq)
        {
            var result = 0;
            freq[node.val] += 1;

            if (node.left == null && node.right == null)
            {
                var odd = 0;
                foreach (var f in freq)
                    odd += f & 1;

                if (odd == 0 || odd == 1)
                    result += 1;
            }

            if (node.left != null)
                result += Dfs(node.left, freq);

            if (node.right != null)
                result += Dfs(node.right, freq);

            freq[node.val] -= 1;
            return result;
        }
    }
}