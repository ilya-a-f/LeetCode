public class Solution
{
    public bool CheckIfPangram(string sentence) =>
        sentence.Aggregate(
            seed: 0,
            func: (a, c) => a | 1 << c - 'a',
            resultSelector: a => a == (1 << 'z' - 'a' + 1) - 1);
}