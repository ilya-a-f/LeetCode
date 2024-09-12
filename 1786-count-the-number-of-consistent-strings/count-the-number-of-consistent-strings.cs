public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var mask = ~Chars(allowed);
        var count = 0;
        foreach (var word in words)
            count += (Chars(word) & mask) == 0 ? 1 : 0;
        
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