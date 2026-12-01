public class Solution
{
    public string ArrangeWords(string text)
    {
        var words = text.ToLower().Split().OrderBy(w => w.Length);
        var result = string.Join(' ', words);
        return char.ToUpper(result[0]) + result[1..];
    }
}