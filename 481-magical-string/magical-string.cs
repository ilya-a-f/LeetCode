public class Solution
{
    public int MagicalString(int n)
    {
        var result = 1;
        var s = new BitArray(n); // true -> 1, false -> 2
        s[0] = true;

        for (int read = 2, write = 3; write < n; read++)
        {
            var count = s[read] ? 1 : 2;
            var take = Math.Min(n - write, count);

            if (int.IsEvenInteger(read))
            {
                result += take;
                if (take --> 0) s[write++] = true;
                if (take --> 0) s[write++] = true;
            }
            else
                write += take;
        }

        return result;
    }
}