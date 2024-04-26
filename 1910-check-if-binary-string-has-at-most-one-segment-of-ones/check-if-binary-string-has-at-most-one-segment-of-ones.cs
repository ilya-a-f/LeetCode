public class Solution
{
    public bool CheckOnesSegment(string s)
    {
        var found0 = false;
        var found01 = false;

        for (var i = 0; !found01 && i < s.Length; i++)
        {
            found0 |= s[i] == '0';
            found01 |= s[i] == '1' && found0;
        }

        return !found01;
    }
}