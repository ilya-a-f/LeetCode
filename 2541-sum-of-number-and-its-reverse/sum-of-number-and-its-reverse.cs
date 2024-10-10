public class Solution
{
    public bool SumOfNumberAndReverse(int num)
    {
        for (var i = 0; i <= num; i++)
        {
            var rev = 0;

            for (var n = i; n != 0; n /= 10)
                rev = rev * 10 + n % 10;
            
            if (i + rev == num)
                return true;
        }

        return false;
    }
}