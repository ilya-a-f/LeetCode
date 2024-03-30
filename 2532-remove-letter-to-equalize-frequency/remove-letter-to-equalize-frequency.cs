public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = new int['z' + 1];
        foreach(var letter in word)
            freq[letter] += 1;

        for (var letter = 'a'; letter <= 'z'; letter++)
        {
            if (freq[letter] == 0)
                continue;

            freq[letter] -= 1;

            var value = freq.First(f => f > 0);
            if (freq.All(f => f == value || f == 0))
            {
                return true;
            }

            freq[letter] += 1;
        }

        return false;
    }
}