public class Solution {
    public IList<TreeNode> AllPossibleFBT(int n) {
        if ((n & 1) == 0) return new List<TreeNode>();

        var dp = new List<TreeNode>[n + 1];
        for (var i = 0; i <= n; ++i) dp[i] = new List<TreeNode>();
        dp[1].Add(new TreeNode(0));
        for (var count = 3; count <= n; count += 2) {
            for (var left = 1; left < count; left += 2) {
                var right = count - 1 - left;
                foreach (var l in dp[left]) {
                    foreach (var r in dp[right]) {
                        var root = new TreeNode(0, Clone(l), Clone(r));
                        dp[count].Add(root);
                    }
                }
            }
        }
        return dp[n];
    }

    TreeNode Clone(TreeNode node) {
        if (node == null) return null;
        var root = new TreeNode(0);
        root.left = Clone(node.left);
        root.right = Clone(node.right);
        return root;
    }
}