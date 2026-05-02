public class Solution
{
    public int RotatedDigits(int n)
    {
        var result = 0;

        for (var i = 1; i <= n; i++)
            result += IsGood(i) ? 1 : 0;
        
        return result;        
    }

    bool IsGood(int num)
    {
        var found = false;

        while (num > 0)
        {
            var d = num % 10;
            if (d == 3 || d == 4 || d == 7)
                return false;
            
            if (d == 2 || d == 5 || d == 6 || d == 9)
                found = true;

            num /= 10;
        }

        return found;
    }
}