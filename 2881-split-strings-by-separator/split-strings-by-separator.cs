public class Solution
{
    public IList<string> SplitWordsBySeparator(IList<string> words, char separator) =>
        words.SelectMany(word => Split(word, separator)).ToList();

    public IEnumerable<string> Split(string word, char separator)
    {
        var buffer = new StringBuilder();

        foreach (var ch in word)
        {
            if (ch == separator)
            {
                if (buffer.Length != 0)
                    yield return buffer.ToString();

                buffer.Clear();
            }
            else
            {
                buffer.Append(ch);
            }
        }

        if (buffer.Length != 0)
            yield return buffer.ToString();
    }
}