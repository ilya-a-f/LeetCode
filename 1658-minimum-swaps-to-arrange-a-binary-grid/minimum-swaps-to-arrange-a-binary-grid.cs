public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var last1 = Array.ConvertAll(
            grid, row => row.LastIndexOf(1));

        for (var target = 0; target < n; target++)
        {
            if (TryFindNearestValidRow(target, out var source))
                result += BubbleUpRow(target, source);
            else
                return -1;
        }

        return result;

        bool TryFindNearestValidRow(int target, out int source)
        {
            for (source = target; source < n; source++)
            {
                if (last1[source] <= target)
                    return true;
            }

            return false;
        }

        int BubbleUpRow(int target, int source)
        {
            for (var i = source; i > target; i--)
            {
                ref var a = ref last1[i - 1];
                ref var b = ref last1[i];
                (a, b) = (b, a);
            }

            return source - target;
        }
    }
}