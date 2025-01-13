public class Solution
{
    public int HammingDistance(int x, int y)
    {
        var result = 0;
        for (var d = x ^ y; d > 0; result++, d &= d - 1);
        return result;
    }
}