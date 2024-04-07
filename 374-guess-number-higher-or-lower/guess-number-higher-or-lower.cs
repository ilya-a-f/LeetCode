public class Solution : GuessGame
{
    public int GuessNumber(int n)
    {
        var left = 1;
        var right = n;

        while (left <= right)
        {
            var num = left + (right - left) / 2;

            if (guess(num) > 0)
            {
                left = num + 1;
            }
            else
            {
                right = num - 1;
            }
        }

        return left;
    }
}