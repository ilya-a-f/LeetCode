public class Solution
{
    public bool IsSumEqual(string firstWord, string secondWord, string targetWord) =>
        NumericalValue(firstWord) + NumericalValue(secondWord) == NumericalValue(targetWord);

    int LetterValue(char c) => c - 'a';

    int NumericalValue(string s) => Convert.ToInt32(string.Concat(s.Select(LetterValue)));
}