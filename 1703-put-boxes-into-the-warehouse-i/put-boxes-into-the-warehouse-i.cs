public class Solution
{
    public int MaxBoxesInWarehouse(int[] boxes, int[] warehouse)
    {
        var result = 0;
        var boxIndex = 0;
        var min = int.MaxValue;
        var n = warehouse.Length;
        var minHeights = new int[n];

        for (var i = 0; i < n; i++)
        {
            min = Math.Min(min, warehouse[i]);
            minHeights[i] = min;
        }

        Array.Sort(boxes);
        Array.Reverse(minHeights);

        foreach (var minHeight in minHeights)
        {
            if (boxIndex == boxes.Length)
                break;

            if (boxes[boxIndex] > minHeight)
                continue;

            boxIndex += 1;
            result += 1;
        }

        return result;
    }
}