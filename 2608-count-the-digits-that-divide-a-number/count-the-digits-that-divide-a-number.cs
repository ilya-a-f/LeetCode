public class Solution
{
    public int CountDigits(int num) =>
        num.ToString().Count(c => num % (c - '0') == 0);
}