public class Solution
{
    public string SmallestPalindrome(string s)
    {
        var buff = s.ToCharArray();
        var span = buff.AsSpan();
        var half = s.Length / 2;
        span[..half].Sort();
        span[..half].CopyTo(span[^half..]);
        span[^half..].Reverse();
        return new string(buff);
    }
}