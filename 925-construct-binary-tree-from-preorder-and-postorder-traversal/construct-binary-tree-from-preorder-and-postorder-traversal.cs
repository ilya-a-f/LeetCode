public class Solution
{
    public TreeNode ConstructFromPrePost(ReadOnlySpan<int> preorder, ReadOnlySpan<int> postorder)
    {
        //System.Diagnostics.Debug.Assert(preorder.Length == postorder.Length);

        if (preorder.Length == 0)
            return null;

        if (preorder.Length == 1)
            return new TreeNode(preorder[0]);

        if (preorder[1] == postorder[^2])
            return new TreeNode(preorder[0],
                ConstructFromPrePost(preorder[1..], postorder[..^1]));

        var i = preorder.IndexOf(postorder[^2]);
        var j = postorder.IndexOf(preorder[1]) + 1;

        return new TreeNode(preorder[0],
            ConstructFromPrePost(preorder[1..i], postorder[..j]),
            ConstructFromPrePost(preorder[i..], postorder[j..^1]));
    }
}