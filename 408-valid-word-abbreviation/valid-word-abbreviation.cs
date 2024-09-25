public class Solution
{
    public bool ValidWordAbbreviation(string word, string abbr)
    {
        var wordIdx = 0;
        var abbrIdx = 0;

        while (abbrIdx < abbr.Length)
        {
            if (char.IsLetter(abbr[abbrIdx]))
            {
                if (wordIdx >= word.Length || word[wordIdx] != abbr[abbrIdx])
                    return false;
                
                wordIdx += 1;
                abbrIdx += 1;
            }
            else
            {
                var num = abbr[abbrIdx] - '0';

                if (num == 0)
                    return false;
                
                while (++abbrIdx < abbr.Length && char.IsDigit(abbr[abbrIdx]))
                    num = num * 10 + abbr[abbrIdx] - '0';
                
                wordIdx += num;
            }
        }

        return wordIdx == word.Length;
    }
}