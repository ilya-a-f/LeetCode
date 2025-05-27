public class Solution
{
    public int DifferenceOfSums(int n, int m)
    {
        var result = n * (n + 1) / 2;
        var a = m;
        var d = m;
        var k = n / m;
        var num2 = (2 * a + d * (k - 1)) * k;
        result -= num2;
        return result;
    }
}