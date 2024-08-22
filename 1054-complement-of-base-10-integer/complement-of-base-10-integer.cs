public class Solution
{
    public int BitwiseComplement(int n) =>
        n ^ -1 >>> Math.Min(int.LeadingZeroCount(n), 31);
}