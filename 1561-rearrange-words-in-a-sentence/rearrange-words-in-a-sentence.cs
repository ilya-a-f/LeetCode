public class Solution
{
    public string ArrangeWords(string text)
    {
        var result = new StringBuilder(text.Length);
        var words = text.Split().OrderBy(w => w.Length);

        foreach (var word in words)
        {
            if (char.IsUpper(word[0]))
                result.Append(word.ToLower());
            else
                result.Append(word);

            if (result.Length < text.Length)
                result.Append(' ');
        }

        result[0] = char.ToUpper(result[0]);
        return result.ToString();
    }
}