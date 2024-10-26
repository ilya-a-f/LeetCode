public class Solution
{
    public int PossibleStringCount(string word) =>
        1 + word.Skip(1).Zip(word).Count(p => p.First == p.Second);
}