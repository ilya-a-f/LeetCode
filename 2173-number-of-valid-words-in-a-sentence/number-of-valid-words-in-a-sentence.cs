public class Solution
{
    public int CountValidWords(string sentence)
    {
        foreach (var word in words(sentence))
            Console.WriteLine(word);

        return words(sentence).Count();
    }

    IEnumerable<string> words(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Where(word => Rule1(word) && Rule2(word) && Rule3(word));

    bool Rule1(string word) => word.Count(char.IsDigit) == 0;

    bool Rule2(string word) => word.Count(c => c == '-') switch
            {
                0 => true,
                1 => word[0] != '-' && char.IsLetter(word[word.IndexOf('-') - 1]) &&
                    word[^1] != '-' && char.IsLetter(word[word.IndexOf('-') + 1]),
                _ => false,
            };

    bool Rule3(string word) => word[..^1].Count("!.,".Contains) == 0;        
}