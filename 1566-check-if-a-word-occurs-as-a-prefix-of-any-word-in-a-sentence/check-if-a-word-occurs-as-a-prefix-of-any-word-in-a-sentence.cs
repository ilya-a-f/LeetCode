public class Solution
{
    public int IsPrefixOfWord(string sentence, string searchWord)
    {
        var index = 0;

        for (var i = 0; i < sentence.Length; i++)
        {
            if (i == 0 || sentence[i - 1] == ' ')
            {
                index += 1;

                if (sentence.AsSpan(i).StartsWith(searchWord))
                {
                    return index;
                }
            }
        }

        return -1;
    }
}