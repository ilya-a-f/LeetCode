public class Solution
{
    public string ArrangeWords(string text)
    {
        var index = 0;
        var buffer = new char[text.Length];
        var words = text.Split().OrderBy(w => w.Length);

        foreach (var word in words)
        {
            buffer[index++] = char.ToLower(word[0]);
            word.AsSpan(1..).CopyTo(buffer.AsSpan(index..));
            index += word.Length - 1;

            if (index < text.Length)
                buffer[index++] = ' ';
        }

        buffer[0] = char.ToUpper(buffer[0]);
        return new string(buffer);
    }
}