public class Solution
{
    static char[] letters = "abcdefghijklmnopqrstuvwxyz".ToCharArray();

    public int NumDifferentIntegers(string word) => word
        .Split(letters, StringSplitOptions.RemoveEmptyEntries)
        .Select(number => number.TrimStart('0'))
        .Distinct()
        .Count();
}