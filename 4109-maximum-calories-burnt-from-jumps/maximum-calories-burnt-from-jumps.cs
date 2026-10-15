public class Solution
{
    public long MaxCaloriesBurnt(int[] heights)
    {
        Array.Sort(heights);

        var cur = 0;
        var left = 0;
        var right = heights.Length - 1;
        var result = 0L;

        for (var i = 0; i < heights.Length; i++)
        {
            if (int.IsOddInteger(i))
            {
                var jump = cur - heights[left];
                result += 1L * jump * jump;
                cur = heights[left++];
            }

            if (int.IsEvenInteger(i))
            {
                var jump = cur - heights[right];
                result += 1L * jump * jump;
                cur = heights[right--];
            }
        }

        return result;
    }
}