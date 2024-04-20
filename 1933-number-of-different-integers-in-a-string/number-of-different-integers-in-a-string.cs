public class Solution
{
    static char[] letters = Enumerable
        .Range('a', 'z' - 'a' + 1)
        .Select(c => (char)c)
        .ToArray();

    public int NumDifferentIntegers(string word) => word
        .Split(letters, StringSplitOptions.RemoveEmptyEntries)
        .Select(digit => digit.TrimStart('0'))
        .Distinct()
        .Count();
}