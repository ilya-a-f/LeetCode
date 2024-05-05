public class Solution
{
    public const int alphabet = 'z' - 'a' + 1;

    public IList<string> CommonChars(string[] words)
    {
        var common = new int[alphabet];
        Array.Fill(common, int.MaxValue);

        foreach (var word in words)
        {
            var chars = CountCharacters(word);

            for (var i = 0; i < alphabet; i++)
                common[i] = Math.Min(common[i], chars[i]);
        }

        var result = new List<string>();

        for (var i = 0; i < alphabet; i++)
        for (var j = 0; j < common[i]; j++)
        {
            var ch = (char)('a' + i);
            result.Add(ch.ToString());
        }

        return result;
    }

    public int[] CountCharacters(string characters)
    {
        var counter = new int[alphabet];

        foreach (var c in characters)
            counter[c - 'a'] += 1;

        return counter;
    }
}