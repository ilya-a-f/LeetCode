public class Solution
{
    public int[] FindBuildings(int[] heights)
    {
        var maxHeight = 0;
        var result = new Stack<int>();

        for (var i = heights.Length - 1; i >= 0; i--)
        {
            var height = heights[i];
            if (height > maxHeight)
                result.Push(i);
            
            maxHeight = Math.Max(height, maxHeight);
        }

        return [..result];
    }
}