public class Solution
{
    public int MaxBoxesInWarehouse(int[] boxes, int[] warehouse)
    {
        var result = 0;
        var prev = int.MaxValue;
        var n = warehouse.Length;
        var prefixMin = new int[n];

        Array.Sort(boxes);

        for (var i = 0; i < n; i++)
            prev = prefixMin[i] = Math.Min(prev, warehouse[i]);

        for (int i = n - 1, j = 0; i >= 0 && j < boxes.Length; i--)
        {
            if (prefixMin[i] >= boxes[j])
            {
                result += 1;
                j += 1;
            }
        }

        return result;
    }
}