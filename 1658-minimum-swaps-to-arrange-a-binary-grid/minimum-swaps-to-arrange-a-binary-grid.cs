public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var lastOneIndex = new int[n];

        for (var r = 0; r < n; r++)
            lastOneIndex[r] = grid[r].LastIndexOf(1);

        for (var target = 0; target < n; target++)
        {
            if (TryFindNearestValidRow(target, out var source))
                result += BubbleRowUp(target, source);
            else
                return -1;
        }

        return result;

        bool TryFindNearestValidRow(int target, out int source)
        {
            for (source = target; source < n; source++)
            {
                if (lastOneIndex[source] <= target)
                    return true;
            }

            return false;
        }

        int BubbleRowUp(int target, int source)
        {
            for (var i = source; i > target; i--)
            {
                ref var a = ref lastOneIndex[i - 1];
                ref var b = ref lastOneIndex[i];
                (a, b) = (b, a);
            }

            return source - target;
        }
    }
}