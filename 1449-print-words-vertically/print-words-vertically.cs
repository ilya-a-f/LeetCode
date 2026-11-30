public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var words = s.Split().ToList();
        var result = new List<string>();
        var buffer = new StringBuilder(words.Count);

        for (var line = 0; words.Count > 0; line++)
        {
            buffer.Clear();

            while (words.Count > 0 && words[^1].Length <= line)
                words.RemoveAt(words.Count - 1);

            foreach (var word in words)
            {
                if (line < word.Length)
                    buffer.Append(word[line]);
                else
                    buffer.Append(' ');
            }

            if (buffer.Length > 0)
                result.Add(buffer.ToString());
        }

        return result;
    }
}