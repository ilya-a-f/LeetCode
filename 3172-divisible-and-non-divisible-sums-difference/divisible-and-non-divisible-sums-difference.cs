public class Solution
{
    public int DifferenceOfSums(int n, int m)
    {
        var k = n / m;
        return n * (n + 1) / 2 - (2 * m + m * (k - 1)) * k;
    }
}