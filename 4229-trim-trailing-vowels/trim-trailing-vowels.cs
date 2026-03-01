public class Solution
{
    public string TrimTrailingVowels(string s) =>
        s.TrimEnd("aeiou".ToCharArray());
}