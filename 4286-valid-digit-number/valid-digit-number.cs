public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digit = 0;
        var atLeastOnce = false;

        while (n > 0)
        {
            (n, digit) = int.DivRem(n, 10);
            atLeastOnce |= digit == x;
        }

        return atLeastOnce && digit != x;
    }
}