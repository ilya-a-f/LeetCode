public class Solution
{
    public string ReversePrefix(string s, int k)
    {
        var buffer = s.ToCharArray();
        Array.Reverse(buffer, 0, k);
        return new string(buffer);
    }
}