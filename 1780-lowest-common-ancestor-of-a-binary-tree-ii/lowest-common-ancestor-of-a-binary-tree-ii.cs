public class Solution
{
    public TreeNode LowestCommonAncestor(
        TreeNode root, TreeNode p, TreeNode q)
    {
        var pPath = new List<TreeNode>();
        var qPath = new List<TreeNode>();

        var pFound = TryFindPath(root, p, pPath);
        var qFound = TryFindPath(root, q, qPath);

        return pPath.Zip(qPath)
            .TakeWhile(t => t.First == t.Second)
            .Select(t => t.First)
            .LastOrDefault();
    }

    // recursivly searches path from root to 'target'
    // and returns it in 'path' parameter if found
    public bool TryFindPath(
        TreeNode curr,
        TreeNode target,
        List<TreeNode> path)
    {
        path.Add(curr);
        var found = curr != null &&
        (
            curr == target ||
            TryFindPath(curr.left,  target, path) ||
            TryFindPath(curr.right, target, path)
        );

        if (!found)
        {
            path.RemoveAt(path.Count - 1);
        }

        return found;
    }
}