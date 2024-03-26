public class Solution
{
    public string ThousandSeparator(int n) => n < 1000 ? n.ToString() :
        ThousandSeparator(n / 1000) + "." + new string('0', 2 - (int)Math.Log10(n % 1000)) + (n % 1000);
}