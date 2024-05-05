public class Solution
{
    public bool IsValid(string word) =>
        word.Length >= 3 &&
        word.Any(CharIsVowel) &&
        word.Any(CharIsConsonant) &&
        word.All(CharIsLetterOrDigit);

    public bool CharIsVowel(char c) => "aeiou".Contains(char.ToLower(c));

    public bool CharIsConsonant(char c) => char.IsLetter(c) && !CharIsVowel(c);

    public bool CharIsLetterOrDigit(char c) => char.IsLetterOrDigit(c);
}