public class Solution
{
    public bool SumOfNumberAndReverse(int num)
    {
        for (var i = 0; i <= num; i++)
        {
            var r = 0;

            for (var n = i; n != 0; n /= 10)
                r = r * 10 + n % 10;

            if (i + r == num)
                return true;
        }

        return false;
    }
}