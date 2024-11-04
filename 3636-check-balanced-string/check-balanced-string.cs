public class Solution
{
    public bool IsBalanced(string num) =>
        num.Select((n, i) => (n - '0') * (int.IsEvenInteger(i) ? +1 : -1)).Sum() == 0;
}