public class Solution
{
    public int MinTimeToType(string word) => word
        .Zip(word.Prepend('a'), (a, b) => Math.Abs(a - b))
        .Sum(diff => Math.Min(diff, 26 - diff) + 1);
}