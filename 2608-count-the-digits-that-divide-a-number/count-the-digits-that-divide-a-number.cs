public class Solution
{
    public int CountDigits(int num)
    {
        var n = num;
        var count = 0;

        while (n > 0)
        {
            var digit = n % 10;
            count += num % digit == 0 ? 1 : 0;
            n /= 10;
        }

        return count;
    }
}