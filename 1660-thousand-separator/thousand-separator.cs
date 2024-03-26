public class Solution
{
    public string ThousandSeparator(int n) =>
        n < 1000 ? $"{n}" : $"{ThousandSeparator(n / 1000)}.{n % 1000:d3}";
}