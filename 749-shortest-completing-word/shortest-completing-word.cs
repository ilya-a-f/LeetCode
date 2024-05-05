public class Solution
{
    public string ShortestCompletingWord(string licensePlate, string[] words)
    {
        var licenseChars = CountCharacters(licensePlate);
        return words
            .Where(word => ContainsCharacters(licenseChars, CountCharacters(word)))
            .MinBy(word => word.Length);
    }

    public bool ContainsCharacters(int[] first, int[] second) =>
        first.Zip(second).All(p => p.First <= p.Second);

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];
        var chars = characters.Where(char.IsLetter).Select(char.ToLower);

        foreach (var ch in chars)
            counter[ch - 'a'] += 1;

        return counter;
    }
}