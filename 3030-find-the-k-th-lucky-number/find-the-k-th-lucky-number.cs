public class Solution
{
    public string KthLuckyNumber(int k)
    {
        k += 1;
        var length = int.Log2(k);
        Span<char> result = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            var index = length - i - 1;
            var bit = k >> index & 1;
            result[i] = "47"[bit];
        }

        return new string(result);
    }
}