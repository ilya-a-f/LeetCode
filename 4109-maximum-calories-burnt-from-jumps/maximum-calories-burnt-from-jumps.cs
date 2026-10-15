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
                result += Square(current - heights[right]);
                current = heights[right--];
            }

            if (left <= right)
            {
                result += Square(current - heights[left]);
                current = heights[left++];
            }
        }

        return result;

        static long Square(long num) => num * num;
    }
}