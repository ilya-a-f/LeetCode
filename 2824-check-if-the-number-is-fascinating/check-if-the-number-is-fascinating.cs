public class Solution
{
    public bool IsFascinating(int n) =>
        string.Concat(n, n * 2, n * 3).Order().SequenceEqual("123456789");
}