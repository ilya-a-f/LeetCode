public class Solution
{
    public bool IsPowerOfFour(int n) =>
        int.TrailingZeroCount(n) % 2 == 0 &&
        int.PopCount(n) == 1;
}