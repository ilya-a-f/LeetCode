public class Solution
{
    public IList<string> CommonChars(string[] words)
    {
        var commonChars = CountCharacters(words.First());

        foreach (var word in words.Skip(1))
        {
            var chars = CountCharacters(word);

            for (var i = 0; i < 'z' - 'a' + 1; i++)
                commonChars[i] = Math.Min(commonChars[i], chars[i]);
        }

        var result = new List<string>();
        for (var i = 0; i < 'z' - 'a' + 1; i++)
            while (--commonChars[i] >= 0)
                result.Add(((char)('a' + i)).ToString());

        return result;
    }

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var c in characters)
            if (char.IsLetter(c))
                counter[char.ToLower(c) - 'a'] += 1;

        return counter;
    }
}