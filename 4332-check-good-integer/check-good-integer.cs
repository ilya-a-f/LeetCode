public class Solution
{
    public bool CheckGoodInteger(int n)
    {
        var digitSum = 0;
        var squareSum = 0;

        while (n > 0)
        {
            (n, var digit) = int.DivRem(n, 10);
            squareSum += digit * digit;
            digitSum += digit;
        }

        return squareSum - digitSum >= 50;
    }
}