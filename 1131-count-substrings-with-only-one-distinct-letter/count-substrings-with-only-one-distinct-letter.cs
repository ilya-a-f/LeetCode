public class Solution
{
    public int CountLetters(string s)
    {
        var result = 0;
        var length = 0;
        var prev = '\0';

        foreach (var c in s)
        {
            length = c == prev ? length + 1 : 1;
            result += length;
            prev = c;
        }

        return result;
    }
}