public class Solution
{
    public string ArrangeWords(string text)
    {
        var words = text.Split().OrderBy(w => w.Length);
        var buffer = new char[text.Length];
        Array.Fill(buffer, ' ');
        var index = 0;

        foreach (var word in words)
        {
            buffer[index++] = char.ToLower(word[0]);
            word.AsSpan(1..).CopyTo(buffer.AsSpan(index..));
            index += word.Length;
        }

        buffer[0] = char.ToUpper(buffer[0]);
        return new string(buffer);
    }
}