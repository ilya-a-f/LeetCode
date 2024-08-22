public class Solution
{
    public int BitwiseComplement(int n) =>
        n ^ -1 >>> Math.Min(31, int.LeadingZeroCount(n));
}