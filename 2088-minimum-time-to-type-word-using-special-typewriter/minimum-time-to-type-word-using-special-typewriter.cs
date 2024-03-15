public class Solution
{
    public int MinTimeToType(string word) => word.Length +
        word.Zip(word.Prepend('a')).Sum(p =>
            Math.Min(Math.Abs(p.Item1 - p.Item2), 26 - Math.Abs(p.Item1 - p.Item2)));
}