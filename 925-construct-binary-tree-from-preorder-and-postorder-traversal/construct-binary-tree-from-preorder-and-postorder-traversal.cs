public class Solution
{
    public TreeNode ConstructFromPrePost(ReadOnlySpan<int> preorder, ReadOnlySpan<int> postorder)
    {
        System.Diagnostics.Debug.Assert(preorder.Length == postorder.Length);

        switch (preorder.Length)
        {
            case 0:
            case var _ when preorder[0] != postorder[^1]:
                throw new Exception("Invalid input");

            case 1: return new(preorder[0]);

            case var _ when preorder[1] == postorder[^2]:
                return new TreeNode
                {
                    val = preorder[0],
                    left = ConstructFromPrePost(preorder[1..], postorder[..^1]),
                    right = null,
                };

            case var _ when preorder[1] != postorder[^2]:
                var i = preorder.IndexOf(postorder[^2]);
                var j = postorder.IndexOf(preorder[1]) + 1;
                return new TreeNode
                {
                    val = preorder[0],
                    left = ConstructFromPrePost(preorder[1..i], postorder[..j]),
                    right = ConstructFromPrePost(preorder[i..], postorder[j..^1]),
                };
            
            default:
                throw new Exception("Invalid input");
        }
    }
}