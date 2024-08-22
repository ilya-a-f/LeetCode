public class Solution
{
    public int FindComplement(int num) =>
        num ^ -1 >>> int.LeadingZeroCount(num);
}