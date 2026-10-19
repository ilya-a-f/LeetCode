public class Solution
{
    public int MagicalString(int n)
    {
        var result = 1;
        var sequence = new BitArray(Math.Max(n, 3));
        sequence[0] = true;
        sequence[1] = false;
        sequence[2] = false;

        for (int read = 2, write = 3; write < n; read++)
        {
            var digit = int.IsEvenInteger(read);
            var count = sequence[read] ? 1 : 2;

            while (write < n && count --> 0)
            {
                sequence[write++] = digit;
                result += digit ? 1 : 0;
            }
        }

        return result;
    }
}