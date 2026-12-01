public class Solution
{
    public string ArrangeWords(string text)
    {
        var writer = 0;
        var buffer = new char[text.Length];
        var sorted = text.Split().OrderBy(w => w.Length);

        Array.Fill(buffer, ' ');

        foreach (var (index, word) in sorted.Index())
        {
            word.CopyTo(buffer.AsSpan(writer..));

            if (index == 0)
                buffer[writer] = char.ToUpper(word[0]);
            else
                buffer[writer] = char.ToLower(word[0]);

            writer += word.Length + 1;
        }

        return new string(buffer);
    }
}