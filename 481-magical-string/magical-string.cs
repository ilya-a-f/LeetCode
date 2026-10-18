public class Solution
{
    public int MagicalString(int n)
    {
        var result = 1;
        var buffer = new int[n];
        var len = Math.Min(3, n);
        Array.Copy(new[] { 1, 2, 2 }, buffer, len);

        for (int read = 2, write = 3; write < n; read++)
        {
            var digit = int.IsEvenInteger(read) ? 1 : 2;
            var count = buffer[read];

            while (write < n && count --> 0)
            {
                result += digit == 1 ? 1 : 0;
                buffer[write++] = digit;
            }
        }

        return result;
    }
}