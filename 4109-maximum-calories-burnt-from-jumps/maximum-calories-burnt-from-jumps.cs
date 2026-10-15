public class Solution
{
    public long MaxCaloriesBurnt(int[] heights)
    {
        Array.Sort(heights);

        var left = 0;
        var right = heights.Length - 1;
        var result = 0L;
        var current = 0;

        while (left <= right)
        {
            if (left <= right)
            {
                var diff = current - heights[right];
                result += 1L * diff * diff;
                current = heights[right--];
            }

            if (left <= right)
            {
                var diff = current - heights[left];
                result += 1L * diff * diff;
                current = heights[left++];
            }
        }

        return result;
    }
}