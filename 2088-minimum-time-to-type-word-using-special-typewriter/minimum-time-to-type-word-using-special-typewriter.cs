public class Solution
{
    public int MinTimeToType(string word) => word.Length +
        word.Zip(word.Prepend('a'), (a, b) => Math.Min(Math.Abs(a - b), 26 - Math.Abs(a - b))).Sum();
}