public class Solution
{
    public bool IsSumEqual(string firstWord, string secondWord, string targetWord) =>
        NumericalValue(firstWord) + NumericalValue(secondWord) == NumericalValue(targetWord);

    public int NumericalValue(string s) => s.Aggregate(0, (a, c) => a * 10 + c - 'a');
}