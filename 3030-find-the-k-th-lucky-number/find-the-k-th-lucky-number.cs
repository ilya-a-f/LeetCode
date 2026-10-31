public class Solution
{
    public string KthLuckyNumber(int k)
    {
        var length = int.Log2(k + 1);
        Span<char> buffer = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            if (((k + 1) & 1 << i) == 0)
                buffer[^(i + 1)] = '4';
            else
                buffer[^(i + 1)] = '7';
        }

        return new string(buffer);
    }
}