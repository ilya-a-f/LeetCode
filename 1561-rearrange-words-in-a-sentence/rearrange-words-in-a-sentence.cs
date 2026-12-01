public class Solution
{
    public string ArrangeWords(string text)
    {
        var writer = 0;
        var buffer = new char[text.Length];
        var words = text.Split().OrderBy(w => w.Length);

        Array.Fill(buffer, ' ');

        foreach (var word in words)
        {
            buffer[writer++] = char.ToLower(word[0]);
            word.AsSpan(1..).CopyTo(buffer.AsSpan(writer..));
            writer += word.Length;
        }

        buffer[0] = char.ToUpper(buffer[0]);
        return new string(buffer);
    }
}