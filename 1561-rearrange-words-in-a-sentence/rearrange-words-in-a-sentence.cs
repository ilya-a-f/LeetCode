public class Solution
{
    public string ArrangeWords(string text)
    {
        var words = text.ToLower().Split();
        var ordered = words.OrderBy(w => w.Length);
        var result = string.Join(' ', ordered);
        return char.ToUpper(result[0]) + result[1..];
    }
}