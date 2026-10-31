public class Solution
{
    public string KthLuckyNumber(int k)
    {
        var length = int.Log2(k += 1);
        Span<char> buffer = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            var index = length - i - 1;

            if ((k >> index & 1) == 0)
                buffer[i] = '4';
            else
                buffer[i] = '7';
        }

        return new string(buffer);
    }
}