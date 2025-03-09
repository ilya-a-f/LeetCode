public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var result = 0;
        var length = 1;

        for (var i = 1; i < colors.Length + k - 1; i++)
        {
            var curr = colors[i % colors.Length];
            var prev = colors[(i - 1) % colors.Length];
            length = curr != prev ? length + 1 : 1;
            result += length >= k ? 1 : 0;
        }
        
        return result;
    }
}