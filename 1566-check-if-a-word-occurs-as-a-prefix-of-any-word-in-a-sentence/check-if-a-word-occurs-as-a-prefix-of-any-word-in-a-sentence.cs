public class Solution
{
    public int IsPrefixOfWord(string sentence, string searchWord)
    {
        var index = 1;
        var words = sentence.AsSpan();
        var word = searchWord.AsSpan();

        while (!words.IsEmpty)
        {
            if (words.StartsWith(word))
                return index;

            var i = words.IndexOf(' ');
            if (i == -1)
                return -1;

            words = words[(i+1)..];
            index += 1;
        }

        return -1;
    }
}