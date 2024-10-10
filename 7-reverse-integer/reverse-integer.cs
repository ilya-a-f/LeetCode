public class Solution
{
    public int Reverse(int x)
    {
        try
        {
            var result = 0;

            for (var n = x; n != 0; n /= 10)
                result = checked(result * 10 + n % 10);

            return result;
        }
        catch (OverflowException)
        {
            return 0;
        }
    }
}