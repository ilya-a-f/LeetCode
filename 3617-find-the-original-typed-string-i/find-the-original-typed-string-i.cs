public class Solution
{
    public int PossibleStringCount(string word) =>
        1 + word.Skip(1).Zip(word, (a, b) => a == b).Sum(p => p ? 1 : 0);
}