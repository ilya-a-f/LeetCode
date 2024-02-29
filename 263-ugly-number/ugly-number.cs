public class Solution
{
    public bool IsUgly(int n) => n switch
    {
        _ when n     <= 0 => false,
        _ when n     == 1 => true,
        _ when n % 2 == 0 => IsUgly(n / 2),
        _ when n % 3 == 0 => IsUgly(n / 3),
        _ when n % 5 == 0 => IsUgly(n / 5),
        _                 => false,
    };
}