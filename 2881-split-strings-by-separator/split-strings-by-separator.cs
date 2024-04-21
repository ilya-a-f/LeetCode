public class Solution
{
    public IList<string> SplitWordsBySeparator(IList<string> words, char separator)
    {
        var result = new List<string>();

        foreach (var word in words)
        {
            foreach (var str in Split(word, separator))
            {
                if (!string.IsNullOrEmpty(str))
                {
                    result.Add(str);
                }
            }
        }

        return result;
    }

    public IEnumerable<string> Split(string word, char separator)
    {
        var buffer = new StringBuilder();

        foreach (var ch in word.Append(separator))
        {
            if (ch != separator)
            {
                buffer.Append(ch);
            }
            else
            {
                yield return buffer.ToString();
                buffer.Clear();
            }
        }
    }
}