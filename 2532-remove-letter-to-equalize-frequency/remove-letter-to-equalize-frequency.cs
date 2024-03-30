public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = new int['z' + 1];
        foreach(var letter in word)
            freq[letter] += 1;

        for (var letter = 'a'; letter <= 'z'; letter++)
            if (freq[letter] != 0 && Check(letter))
                return true;

        return false;

        bool Check(char letter)
        {
            freq[letter] -= 1;
            var max = freq.Max();
            if (freq.All(f => f == max || f == 0))
                return true;

            freq[letter] += 1;
            return false;
        }
    }
}