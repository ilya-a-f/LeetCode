public class Solution
{
    public int MinSteps(int n, int d = 2) => n switch
    {
        1                       => 0,
        _ when d > Math.Sqrt(n) => n,
        _ when n % d == 0       => MinSteps(n / d, d) + d,
        _                       => MinSteps(n, d + 1),
    };
}