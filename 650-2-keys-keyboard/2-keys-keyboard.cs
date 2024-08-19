public class Solution
{
    public int MinSteps(int n, int i = 2) => n switch
    {
        1                       => 0,
        _ when i > Math.Sqrt(n) => n,
        _ when n % i == 0       => MinSteps(n / i, i) + i,
        _                       => MinSteps(n, i + 1),
    };
}