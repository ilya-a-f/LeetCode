public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var lo = 0;
        var hi = int.MaxValue;

        while (lo <= hi)
        {
            var mid = lo + (hi - lo) / 2;

            if (CheckCount(root, mid))
                lo = mid + 1;
            else
                hi = mid - 1;
        }

        return hi;
    }

    private bool CheckCount(TreeNode node, int count)
    {
        var mask = 1 << int.Log2(count);

        while ((mask >>>= 1) != 0 && node != null)
        {
            node = (count & mask) switch
            {
                0 => node.left,
                _ => node.right,
            };
        }

        return count == 0 || node != null;
    }
}