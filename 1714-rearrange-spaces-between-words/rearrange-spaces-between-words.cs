public class Solution
{
    public string ReorderSpaces(string text)
    {
        var spaces = text.Count(char.IsWhiteSpace);
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1)
        {
            return words[0] + new string(' ', spaces);
        }
        else
        {
            var (div, rem) = int.DivRem(spaces, words.Length - 1);
            var separator = new string(' ', div);
            var tail = new string(' ', rem);
            return string.Join(separator, words) + tail;
        }
    }
}