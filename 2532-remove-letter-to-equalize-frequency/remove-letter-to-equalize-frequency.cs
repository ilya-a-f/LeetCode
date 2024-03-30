public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = new int['z' - 'a' + 1];
        foreach(var letter in word)
        {
            freq[letter - 'a'] += 1;
        }

        for (var ch = 'a'; ch <= 'z'; ch++)
        {
            freq[ch - 'a'] -= 1;

            var first = freq.First(f => f != 0);
            if (freq.Where(f => f != 0).All(f => f == first))
            {
                return true;
            }

            freq[ch - 'a'] += 1;
        }

        return false;
    }
}