public class Solution
{
    public string RemoveVowels(string s) =>
        string.Concat(s.Where(c => !"aeiou".Contains(c)));
}