public class Solution
{
    public bool CheckOnesSegment(string s)
    {
        var prev = '1';

        foreach (var c in s)
        {
            if (prev == '0' && c == '1')
                return false;
            
            prev = c;
        }

        return true;
    }
}