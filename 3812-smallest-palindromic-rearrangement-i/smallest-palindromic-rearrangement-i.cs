public class Solution
{
    public string SmallestPalindrome(string s)
    {
        var half = s.Length / 2;
        var buffer = s.ToCharArray();
        Array.Sort(buffer, 0, half);
        Array.Sort(buffer, s.Length - half, half);
        Array.Reverse(buffer, s.Length - half, half);
        return new string(buffer);
    }
}