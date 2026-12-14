public class Solution
{
    public string GetSmallestString(int n, int k)
    {
        return string.Create(n, k, static (span, k) =>
        {
            var (div, rem) = int.DivRem(k - span.Length, 'z' - 'a');
            var index = span.Length - div;

            span[..index].Fill('a');
            span[index..].Fill('z');

            if (index > 0)
                span[index - 1] = (char)('a' + rem);
        });
    }
}