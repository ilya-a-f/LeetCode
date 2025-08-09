public class Solution
{
    public bool IsPowerOfTwo(int n) => long.PopCount(n) == 1;
}