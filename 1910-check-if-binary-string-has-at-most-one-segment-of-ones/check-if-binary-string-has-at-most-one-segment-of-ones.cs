public class Solution
{
    public bool CheckOnesSegment(string s)
    {
        var found0 = false;
        var found01 = false;

        foreach (var c in s)
        {
            found0 |= c == '0';
            found01 |= c == '1' && found0;
        }

        return !found01;
    }
}