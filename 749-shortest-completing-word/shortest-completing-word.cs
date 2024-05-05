public class Solution
{
    public string ShortestCompletingWord(string licensePlate, string[] words)
    {
        var result = null as string;
        var licenseChars = CountCharacters(licensePlate);

        foreach (var word in words)
        {
            var isCompleting = true;
            var wordChars = CountCharacters(word);

            for (var i = 0; i < 'z' - 'a' + 1 && isCompleting; i++)
                isCompleting &= wordChars[i] >= licenseChars[i];

            if (isCompleting && (result == null || word.Length < result.Length))
                result = word;
        }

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