public class Solution
{
    public long MaxCaloriesBurnt(int[] heights)
    {
        Array.Sort(heights);

        var left = 0;
        var right = heights.Length - 1;
        var result = 0L;
        var current = 0;

        for (var i = 0; i < heights.Length; i++)
        {
            if (int.IsEvenInteger(i))
            {
                result += Square(current - heights[right]);
                current = heights[right--];
            }

            if (int.IsOddInteger(i))
            {
                result += Square(current - heights[left]);
                current = heights[left++];
            }
        }

        return result;

        static long Square(long num) => num * num;
    }
}