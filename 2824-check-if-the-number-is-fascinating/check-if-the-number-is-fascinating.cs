public class Solution
{
    public bool IsFascinating(int n) =>
        string.Concat(n, 2 * n, 3 * n).Order().SequenceEqual("123456789");
}