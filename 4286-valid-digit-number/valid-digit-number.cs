public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digit = 0;
        var found = false;

        for (; n > 0; n /= 10)
        {
            digit = n % 10;
            found |= digit == x;
        }

        return found && digit != x;
    }
}