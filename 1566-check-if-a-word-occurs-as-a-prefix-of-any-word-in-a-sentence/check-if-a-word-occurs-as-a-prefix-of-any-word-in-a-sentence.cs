public class Solution
{
    public int IsPrefixOfWord(string sentence, string searchWord)
    {
        var index = 1;
        var letter = 0;
        var compare = true;

        foreach (var ch in sentence)
        {
            if (char.IsWhiteSpace(ch))
            {
                index += 1;
                letter = 0;
                compare = true;
            }
            else
            {
                compare &= ch == searchWord.ElementAtOrDefault(letter++);
                if (compare && letter == searchWord.Length)
                {
                    return index;
                }
            }
        }

        return -1;
    }
}