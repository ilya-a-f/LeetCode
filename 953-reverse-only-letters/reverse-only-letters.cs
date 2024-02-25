public class Solution
{
    public string ReverseOnlyLetters(string s)
    {
        var buf = s.ToCharArray();
        var l = 0;
        var r = s.Length - 1;

        while (l < r)
        {
            if (!char.IsLetter(buf[l]))
            {
                l += 1;
            }
            else if (!char.IsLetter(buf[r]))
            {
                r -= 1;
            }
            else
            {
                (buf[l], buf[r]) = (buf[r], buf[l]);
                l += 1;
                r -= 1;
            }
        }

        return new string(buf);
    }
}