public class Solution
{
    public string ThousandSeparator(int n) => n switch
    {
        < 1000 => $"{n}",
        _ => $"{ThousandSeparator(n / 1000)}.{n % 1000:d3}",
    };
}