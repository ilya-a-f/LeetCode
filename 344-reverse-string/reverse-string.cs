public class Solution
{
    public void ReverseString(char[] s)
    {
        for (var i = 0; i < s.Length / 2; i++)
        {
            var j = s.Length - i - 1;
            var tmp = s[i];
            s[i] = s[j];
            s[j] = tmp;
        }
    }
}