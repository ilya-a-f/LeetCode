public class Solution
{
    public bool IsPowerOfFour(int n) =>
        int.PopCount(n) == 1 &&
        int.TrailingZeroCount(n) % 2 == 0;
}