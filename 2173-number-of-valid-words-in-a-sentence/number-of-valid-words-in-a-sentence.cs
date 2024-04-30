using static System.Text.RegularExpressions.Regex;

public class Solution
{
    public int CountValidWords(string sentence) => sentence
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Where(word => Rule1(word) && Rule2(word) && Rule3(word))
        .Count();

    bool Rule1(string word) => IsMatch(word, @"^\D+$");

    bool Rule2(string word) => IsMatch(word, @"^[^-]*$|^[^-]*\w-\w[^-]*$");

    bool Rule3(string word) => IsMatch(word, @"^[^!.,]*.$");
}