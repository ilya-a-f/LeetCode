public class Solution
{
    public int BitwiseComplement(int n) => n switch
    {
        0 => 1,
        _ =>  n ^ (-1 >>> int.LeadingZeroCount(n)),
    };
}