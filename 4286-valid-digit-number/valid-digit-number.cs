public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digit = 0;
        var found = false;

        while (n > 0)
        {
            (n, digit) = int.DivRem(n, 10);
            found |= digit == x;
        }

        return found && digit != x;
    }
}