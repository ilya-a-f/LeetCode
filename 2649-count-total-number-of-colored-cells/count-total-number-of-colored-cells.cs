public class Solution
{
    public long ColoredCells(int n)
    {
        var result = 1L;
        
        for (var i = 1; i < n; i++)
            result += 4 * i;

        return result;
    }
}