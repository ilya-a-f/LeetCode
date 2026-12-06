public class Solution
{
    public int MaxBoxesInWarehouse(int[] boxes, int[] warehouse)
    {
        var result = 0;
        var boxIndex = 0;
        var min = int.MaxValue;
        var n = warehouse.Length;
        var prefixMin = new int[n];

        for (var i = 0; i < n; i++)
        {
            min = Math.Min(min, warehouse[i]);
            prefixMin[i] = min;
        }

        Array.Sort(boxes);
        Array.Reverse(prefixMin);

        foreach (var height in prefixMin)
        {
            if (boxIndex == boxes.Length)
                break;

            if (boxes[boxIndex] > height)
                continue;

            result += 1;
            boxIndex += 1;
        }

        return result;
    }
}