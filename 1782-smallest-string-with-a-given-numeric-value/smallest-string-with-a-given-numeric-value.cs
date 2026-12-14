public class Solution
{
    public string GetSmallestString(int n, int k)
    {
        return string.Create(n, k, (span, k) =>
        {
            var (div, rem) = int.DivRem(k - n, 'z' - 'a');
            var index = n - div;

            span[..index].Fill('a');

            if (index - 1 >= 0)
                span[index - 1] = (char)('a' + rem);

            if (index >= 0)
                span[index..].Fill('z');
        });
    }
}