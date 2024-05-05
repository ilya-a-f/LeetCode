public class Solution
{
    public IList<string> CommonChars(string[] words)
    {
        var result = new List<string>();

        foreach (var ch in words.MinBy(w => w.Length).Distinct())
        {
            var count = words.Min(w => w.Count(c => c == ch));

            while (--count >= 0)
                result.Add(ch.ToString());
        }

        return result;
    }
}