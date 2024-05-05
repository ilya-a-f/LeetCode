public class Solution
{
    public const int alphabetSize = 'z' - 'a' + 1;

    public IList<string> CommonChars(string[] words)
    {
        var commonChars = new int[alphabetSize];
        Array.Fill(commonChars, int.MaxValue);

        foreach (var word in words)
        {
            var chars = CountCharacters(word);

            for (var i = 0; i < alphabetSize; i++)
                commonChars[i] = Math.Min(commonChars[i], chars[i]);
        }

        var result = new List<string>();
        for (var i = 0; i < alphabetSize; i++)
            while (--commonChars[i] >= 0)
                result.Add(((char)('a' + i)).ToString());

        return result;
    }

    public int[] CountCharacters(string characters)
    {
        var counter = new int[alphabetSize];

        foreach (var c in characters)
            counter[c - 'a'] += 1;

        return counter;
    }
}