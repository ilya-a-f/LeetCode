public class Solution
{
    public int MinSteps(int n)
    {
        var result = 0;

        for (var i = 2; i <= (int)Math.Sqrt(n); i++)
        {
            while (n % i == 0)
            {
                n /= i;
                result += i;
            }
        }

        if (n != 1)
            result += n;

        return result;
    }
}