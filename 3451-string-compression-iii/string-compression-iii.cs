public class Solution
{
    public string CompressedString(string word)
    {
        var freq = 0;
        var comp = new StringBuilder();

        for (var i = 0; i < word.Length; i++)
        {
            freq += 1;

            if (freq == 9 || i + 1 == word.Length || word[i + 1] != word[i])
            {
                comp.Append(freq);
                comp.Append(word[i]);
                freq = 0;
            }
        }

        return comp.ToString();
    }
}