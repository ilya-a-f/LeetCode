public class Solution
{
    public string ArrangeWords(string text)
    {
        var result = new StringBuilder(text.Length);

        foreach (var word in text.Split().OrderBy(w => w.Length))
        {
            if (char.IsUpper(word[0]))
            {
                result.Append(char.ToLower(word[0]));
                result.Append(word.AsSpan(1..));
            }
            else
                result.Append(word);
            
            if (result.Length < text.Length)
                result.Append(' ');
        }

        result[0] = char.ToUpper(result[0]);
        return result.ToString();
    }
}