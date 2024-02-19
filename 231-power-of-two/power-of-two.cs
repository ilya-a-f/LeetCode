public class Solution
{
    public bool IsPowerOfTwo(int n) =>
        n > 0 && System.Runtime.Intrinsics.X86.Popcnt.PopCount((uint)n) == 1;
}