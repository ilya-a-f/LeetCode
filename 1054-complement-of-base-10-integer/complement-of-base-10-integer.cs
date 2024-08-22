public class Solution
{
    public int BitwiseComplement(int n) =>
        n == 0 ? 1 : n ^ -1 >>> int.LeadingZeroCount(n);
}