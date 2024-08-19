public class Solution
{
    public int MinSteps(int n, int i = 2, int result = 0) =>
        (n, n % i) switch
        {
            (1, _) => result,
            (_, _) when i > Math.Sqrt(n) => result + n,
            (_, 0) => MinSteps(n / i, i, result + i),
            (_, _) => MinSteps(n, i + 1, result),
        };
}