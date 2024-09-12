public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var count = 0;
        var mask = ~Chars(allowed);

        foreach (var word in words)
            if ((Chars(word) & mask) == 0)
                count += 1;

        return count;

        int Chars(string s)
        {
            var chars = 0;

            foreach (var c in s)
                chars |= 1 << c;

            return chars;
        }
    }
}