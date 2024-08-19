public class Solution
{
    public int MinSteps(int n, int i = 2, int result = 0) => n switch
    {
        1 => result,
        _ when i > Math.Sqrt(n) => result + n,
        _ => n % i == 0 ?
            MinSteps(n / i, i, result + i) :
            MinSteps(n, i + 1, result),
    };
}