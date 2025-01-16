public class Solution
{
    public int CountNodes(TreeNode root)
    {
        var lo = 1;
        var hi = int.MaxValue;

        while (lo <= hi)
        {
            var mid = lo + (hi - lo) / 2;

            if (CheckCount(mid))
                lo = mid + 1;
            else
                hi = mid - 1;
        }

        return hi;

        bool CheckCount(int count)
        {
            var node = root;
            var mask = 1 << int.Log2(count);

            while ((mask >>>= 1) != 0)
            {
                node = (count & mask) != 0 ? node?.right : node?.left;
            }

            return node != null;
        }
    }
}