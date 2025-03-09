public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        for (var i = 0; i < colors.Length + k - 1; i++)
        {
            var curr = colors[i % colors.Length];
            length = curr != prev ? length + 1 : 1;
            result += length >= k ? 1 : 0;
            prev = curr;
        }
        
        return result;
    }
}