public class Solution
{
    public int ResiduePrefixes(string s)
    {
        var chars = 0;
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            chars |= 1 << s[i];

            if ((i + 1) % 3 == int.PopCount(chars))
                result += 1;
        }

        return result;
    }
}