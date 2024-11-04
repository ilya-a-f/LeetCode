public class Solution
{
    public bool IsBalanced(string num, int sign = 1) =>
        num.Sum(n => (n - '0') * (sign *= -1)) == 0;
}