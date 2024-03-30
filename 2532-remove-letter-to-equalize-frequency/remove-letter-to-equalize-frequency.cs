public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = new int['z' - 'a' + 1];
        foreach (var letter in word)
            freq[letter - 'a'] += 1;

        for (var letter = 'a'; letter <= 'z'; letter++)
            if (freq[letter - 'a'] != 0 && Check(freq, letter - 'a'))
                return true;

        return false;
    }

    bool Check(int[] freq, int ch)
    {        
        freq[ch] -= 1;
        var val = freq.First(f => f != 0);
        if (freq.All(f => f == val || f == 0))
            return true;

        freq[ch] += 1;
        return false;
    }
}