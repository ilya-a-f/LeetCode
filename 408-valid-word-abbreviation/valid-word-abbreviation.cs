public class Solution
{
    public bool ValidWordAbbreviation(string word, string abbr)
    {
        var wordIdx = 0;
        var abbrIdx = 0;

        while (abbrIdx < abbr.Length && wordIdx < word.Length)
        {
            switch (abbr[abbrIdx])
            {
                case var c when char.IsLetter(c) && word[wordIdx] != c:
                    return false;

                case var c when char.IsLetter(c) && word[wordIdx] == c:
                    wordIdx += 1;
                    abbrIdx += 1;
                    break;

                case '0':
                    return false;

                case var d when char.IsDigit(d) && d != '0':
                    var n = d - '0';

                    while (++abbrIdx < abbr.Length && char.IsDigit(abbr[abbrIdx]))
                        n = n * 10 + abbr[abbrIdx] - '0';

                    wordIdx += n;
                    break;

                default:
                    throw new InvalidOperationException("Something went wrong");
            }
        }

        return wordIdx == word.Length && abbrIdx == abbr.Length;
    }
}