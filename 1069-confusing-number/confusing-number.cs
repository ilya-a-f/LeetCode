public class Solution
{
    public bool ConfusingNumber(int n)
    {
        var m = 0;

        for (var i = n; i > 0; i /= 10)
        {
            if (TryRotate(i % 10, out var rotated))
                m = m * 10 + rotated;
            else
                return false;
        }

        return m != n;
    }

    public bool TryRotate(int digit, out int rotated)
    {
        rotated = digit switch
        {
            0 => 0,
            1 => 1,
            6 => 9,
            8 => 8,
            9 => 6,
            _ => -1,
        };

        return rotated != -1;
    }
}