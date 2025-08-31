public class Solution
{
    public int[] FindBuildings(int[] heights)
    {
        var height = 0;
        var result = new Stack<int>();

        for (var i = heights.Length - 1; i >= 0; i--)
        {
            if (heights[i] > height)
            {
                height = heights[i];
                result.Push(i);
            }
        }

        return [..result];
    }
}