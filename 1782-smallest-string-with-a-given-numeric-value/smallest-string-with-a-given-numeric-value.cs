public class Solution
{
    public string GetSmallestString(int n, int k)
    {
        return string.Create(n, k, (span, k) =>
        {
            span.Fill('a');
            var (div, rem) = int.DivRem(k - n, 25);

            if (div > 0)
                span[^div..].Fill('z');
            
            if (rem > 0)
                span[^(div + 1)] = (char)(rem + 'a');
        });
    }
}