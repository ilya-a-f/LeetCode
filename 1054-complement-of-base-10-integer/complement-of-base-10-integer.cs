public class Solution
{
    public int BitwiseComplement(int n) =>
        n ^ -1 >>> int.LeadingZeroCount(n | 1);
}