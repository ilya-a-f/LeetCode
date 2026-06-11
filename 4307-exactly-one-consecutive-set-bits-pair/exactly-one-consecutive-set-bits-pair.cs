public class Solution
{
    public bool ConsecutiveSetBits(int n)
    {
        var count = 0;

        for (var a = n; a > 0; a >>= 1)
            count += (a & 3) == 3 ? 1 : 0;

        return count == 1;
    }
}