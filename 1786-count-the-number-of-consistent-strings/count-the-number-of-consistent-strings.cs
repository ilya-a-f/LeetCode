public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var chars = 0;
        var count = words.Length;

        foreach (var c in allowed)
            chars |= 1 << c;

        foreach (var word in words)
        foreach (var @char in word)
        {
            if ((chars >> @char & 1) == 0)
            {
                count -= 1;
                break;
            }
        }

        return count;
    }
}