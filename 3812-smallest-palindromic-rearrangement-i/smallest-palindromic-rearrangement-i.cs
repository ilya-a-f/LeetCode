public class Solution
{
    public string SmallestPalindrome(string s)
    {
        var half = s.Length / 2;
        var buffer = s.ToCharArray();
        var span = buffer.AsSpan();
        span[..half].Sort();
        span[^half..].Sort();
        span[^half..].Reverse();
        return new string(buffer);
    }
}