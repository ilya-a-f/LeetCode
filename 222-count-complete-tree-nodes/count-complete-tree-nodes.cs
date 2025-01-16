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
            var path = Convert.ToString(count, 2);

            foreach (var dir in path.Skip(1))
            {
                node = dir switch
                {
                    '0' => node?.left,
                    '1' => node?.right,
                };
            }

            return node != null;
        }
    }
}