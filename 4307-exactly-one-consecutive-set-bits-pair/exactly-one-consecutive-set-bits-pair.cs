public class Solution
{
    public bool ConsecutiveSetBits(int n)
    {
        var count = 0;

        for (var a = n; a > 0 && count <= 1; a >>= 1)
            count += (a & 0b11) == 0b11 ? 1 : 0;

        return count == 1;
    }
}