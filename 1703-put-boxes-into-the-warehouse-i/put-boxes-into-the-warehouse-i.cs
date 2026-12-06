public class Solution
{
    public int MaxBoxesInWarehouse(int[] boxes, int[] warehouse)
    {
        var result = 0;
        var n = warehouse.Length;
        var prefix = new int[n];
        var prev = int.MaxValue;

        for (var i = 0; i < n; i++)
            prev = prefix[i] = Math.Min(warehouse[i], prev);

        Array.Sort(boxes);

        for (int i = n - 1, j = 0; i >= 0; i--)
        {
            if (j < boxes.Length && boxes[j] <= prefix[i])
            {
                result += 1;
                j += 1;
            }
        }

        return result;
    }
}