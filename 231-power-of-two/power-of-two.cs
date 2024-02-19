public class Solution
{
    public bool IsPowerOfTwo(int n) => n > 0 && int.PopCount(n) == 1;
}