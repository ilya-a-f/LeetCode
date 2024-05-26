public class Solution
{
    public string CompressedString(string word)
    {
        var result = new StringBuilder();
        var length = 0;

        for (var i = 0; i < word.Length; i++)
        {
            length += 1;

            if (i + 1 == word.Length || word[i] != word[i + 1] || length == 9)
            {
                result.Append($"{length}{word[i]}");
                length = 0;
            }
        }

        return result.ToString();
    }
}