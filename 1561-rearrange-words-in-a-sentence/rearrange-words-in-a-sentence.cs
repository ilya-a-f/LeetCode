public class Solution
{
    public string ArrangeWords(string text)
    {
        var result = new StringBuilder(text.Length);

        foreach (var word in text.Split().OrderBy(w => w.Length))
        {
            result.Append(word.ToLower());

            if (result.Length < text.Length)
                result.Append(' ');
        }

        result[0] = char.ToUpper(result[0]);
        return result.ToString();
    }
}