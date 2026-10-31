public class Solution
{
    public string KthLuckyNumber(int k)
    {
        var length = int.Log2(k + 1);
        Span<char> buffer = stackalloc char[length];

        while (k > 0)
        {
            k -= 1;
            (k, var rem) = int.DivRem(k, 2);
            buffer[--length] = rem == 0 ? '4' : '7';
        }

        return new string(buffer);
    }
}