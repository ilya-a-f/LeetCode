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
            var height = int.IsEvenInteger(i)
                ? heights[right--]
                : heights[left++];

            long jump = cur - height;
            result += jump * jump;
            cur = height;
        }

        return result;
    }
}