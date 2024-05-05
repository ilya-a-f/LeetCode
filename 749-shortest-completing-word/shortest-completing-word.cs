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

            if (isCompleting && (word.Length < (result?.Length ?? int.MaxValue)))
                result = word;
        }

        return result;
    }

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var ch in characters)
        {
            if (char.IsLetter(ch))
            {
                var i = char.ToLower(ch) - 'a';
                counter[i] += 1;
            }
        }

        return counter;
    }
}