public class Solution
{
    public bool ThreeFibonacciSum(int n)
    {
        var (f1, f2) = (0, 1);

        while (f1 + f2 + (f1 + f2) < n)
            (f1, f2) = (f2, f1 + f2);

        return f1 + f2 + (f1 + f2) == n;
    }
}