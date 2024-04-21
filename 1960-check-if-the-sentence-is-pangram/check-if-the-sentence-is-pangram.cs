public class Solution
{
    public bool CheckIfPangram(string sentence) =>
        sentence.Aggregate(
            0,
            (a, c) => a | 1 << c - 'a',
            a => a == (1 << 'z' - 'a' + 1) - 1);
}