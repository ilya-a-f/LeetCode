public class Solution
{
    public TreeNode ConstructFromPrePost(ReadOnlySpan<int> preorder, ReadOnlySpan<int> postorder)
    {
        System.Diagnostics.Debug.Assert(preorder.Length == postorder.Length);

        switch (preorder.Length)
        {
            case 0: return null;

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

        //Console.WriteLine($"cons pre={Print(preorder)} post={Print(postorder)}");
        //Console.WriteLine($"i={i} of {postorder[^2]}");
        //Console.WriteLine($"j={j} of {preorder[1]}");

        string Print(ReadOnlySpan<int> span)
        {
            var buf = new StringBuilder();
            buf.Append('[');
            foreach (var num in span)
            {
                buf.Append(num);
                buf.Append(',');
            }

            buf.Append(']');
            return buf.ToString();
        } 
    }
}