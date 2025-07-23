public class Solution
{
    public bool CheckDivisibility(int n)
    {
        var sum = 0;
        var mul = 1;

        for (var i = n; i > 0; i /= 10)
        {
            sum += i % 10;
            mul *= i % 10;
        }

        return n % (sum + mul) == 0;
    }
}