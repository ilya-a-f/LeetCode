public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var mask = ~Chars(allowed);
        return words.Count(word => (Chars(word) & mask) == 0);

        int Chars(string s)
        {
            var chars = 0;

            foreach (var c in s)
                chars |= 1 << c;
            
            return chars;
        }
    }
}