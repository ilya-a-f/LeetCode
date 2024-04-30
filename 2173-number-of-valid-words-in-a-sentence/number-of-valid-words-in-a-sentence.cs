using static System.Text.RegularExpressions.Regex;

public class Solution
{
    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Where(word => Rule1(word) && Rule2(word) && Rule3(word))
        .Count();

    bool Rule1(string word) => IsMatch(word, @"^\D+$");

    bool Rule2(string word) => word.Count(c => c == '-') switch
            {
                0 => true,
                1 => word[0] != '-' && char.IsLetter(word[word.IndexOf('-') - 1]) &&
                    word[^1] != '-' && char.IsLetter(word[word.IndexOf('-') + 1]),
                _ => false,
            };

    bool Rule3(string word) => IsMatch(word, @"^[^!.,]*.$");
}