public class Solution
{
    public bool ConfusingNumber(int n)
    {
        var s = 0;

        for (var i = n; i > 0; i /= 10)
        {
            var d = (i % 10) switch
            {
                0 => 0,
                1 => 1,
                6 => 9,
                8 => 8,
                9 => 6,
                _ => -1,
            };

            if (d == -1)
                return false;
            
            s = s * 10 + d;
        }

        return s != n;        
    }
}