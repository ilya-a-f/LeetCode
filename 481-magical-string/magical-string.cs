public class Solution
{
    public int MagicalString(int n)
    {
        if (n <= 3)
            return 1;

        var result = 1;
        var buffer = new byte[n];
        new byte[] { 1, 2, 2 }.CopyTo(buffer);

        for (int read = 2, write = 3; write < n; read++)
        {
            var digit = (byte)(read % 2 + 1);
            var count = buffer[read];

            while (write < n && count --> 0)
            {
                buffer[write++] = digit;
                result += 2 - digit;
            }
        }

        return result;
    }
}