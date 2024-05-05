public class Solution
{
    public IList<string> CommonChars(string[] words) =>
        Enumerable.Range('a', 'z' - 'a' + 1).SelectMany(i =>
        {
            var ch = (char)i;
            var count = words.Min(word => word.Count(c => c == ch));
            return Enumerable.Repeat(ch.ToString(), count);
        }).ToList();
}