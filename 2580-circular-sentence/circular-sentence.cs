public class Solution
{
    public bool IsCircularSentence(string sentence)
    {
        var result = true;

        for (var i = 0; i < sentence.Length && result; i++)
            result &= !char.IsWhiteSpace(sentence[i]) ||
                sentence[i - 1] == sentence[i + 1];

        return result && sentence[0] == sentence[^1];
    }
}