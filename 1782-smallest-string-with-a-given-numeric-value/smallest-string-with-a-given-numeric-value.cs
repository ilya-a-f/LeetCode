public class Solution
{
    public string GetSmallestString(int n, int k)
    {
        return string.Create(n, k, static (span, k) =>
        {
            var n = span.Length;
            var (div, rem) = int.DivRem(k - n, 'z' - 'a');
            var index = n - div;

            span[..index].Fill('a');
            span[index..].Fill('z');

            if (index > 0 && rem > 0)
                span[index - 1] = (char)('a' + rem);
        });
    }
}