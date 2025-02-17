public class Solution
{
    public bool ConfusingNumber(int n)
    {
        var rotated = 0;

        for (var i = 1; i <= n; i *= 10)
        {
            var r = (n / i % 10) switch
            {
                0 => 0,
                1 => 1,
                6 => 9,
                8 => 8,
                9 => 6,
                _ => int.MinValue,
            };

            if (r == int.MinValue)
                return false;

            rotated = rotated * 10 + r;
        }

        return rotated != n;
    }
}