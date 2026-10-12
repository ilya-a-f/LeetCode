public class Solution
{
    public bool ThreeFibonacciSum(int n)
    {
        var f1 = 0;
        var f2 = 1;

        while (f1 * 2 + f2 * 2 < n)
            (f1, f2) = (f2, f1 + f2);

        return f1 * 2 + f2 * 2 == n;
    }
}