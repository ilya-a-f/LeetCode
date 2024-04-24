public class Solution
{
    public int PercentageLetter(string s, char letter) =>
        100 * s.Count(c => c == letter) / s.Length;
}