public class Solution
{
    public int MinTimeToType(string word) => word.Length +
        word.Zip(word.Prepend('a'), (a, b) => Math.Abs(a - b))
            .Sum(d => Math.Min(d, 26 - d));
}