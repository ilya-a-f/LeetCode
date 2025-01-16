public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var min = 0;
        var max = int.MaxValue;

        while (min <= max)
        {
            var mid = min + (max - min) / 2;

            if (CheckCount(root, mid))
                min = mid + 1;
            else
                max = mid - 1;
        }

        return max;
    }

    private bool CheckCount(TreeNode node, int count)
    {
        var mask = 1 << int.Log2(count);

        while (node != null && (mask >>>= 1) != 0)
        {
            node = (count & mask) switch
            {
                0 => node.left,
                _ => node.right,
            };
        }

        return node != null || count == 0;
    }
}