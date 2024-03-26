public class Solution
{
    public string ThousandSeparator(int n) => n < 1000 ? n.ToString() :
        ThousandSeparator(n / 1000) + "." + (n % 1000).ToString().PadLeft(3, '0');
}