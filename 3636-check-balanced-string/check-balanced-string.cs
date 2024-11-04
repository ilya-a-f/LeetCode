public class Solution
{
    public bool IsBalanced(string num) =>
        num.Select((n, i) => int.IsEvenInteger(i) ? n - '0' : '0' - n).Sum() == 0;
}