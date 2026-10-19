public class Solution
{
    public int MagicalString(int n)
    {
        var result = 1;
        var s = new BitArray(n); // true -> 1, false -> 2
        s[0] = true;

        for (int read = 2, write = 3; write < n; read++)
        {
            var isOne = int.IsEvenInteger(read);
            var count = s[read] ? 1 : 2;

            while (write < n && count --> 0)
            {
                result += isOne ? 1 : 0;
                s[write++] = isOne;
            }
        }

        return result;
    }
}