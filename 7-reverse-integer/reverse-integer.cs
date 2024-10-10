public class Solution
{
    public int Reverse(int x)
    {
        try
        {
            var result = 0;

            while (x != 0)
            {
                (x, var r) = int.DivRem(x, 10);
                result = checked(result * 10 + r);
            }

            return result;
        }
        catch (OverflowException)
        {
            return 0;
        }
    }
}